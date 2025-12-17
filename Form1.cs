using System;
using System.Windows.Forms;
using System.Drawing; 
using System.IO; // для работы с путями к файлам

namespace TamagotchiGameClean 
{
    public class Form1 : Form 
    {
        private Tamagotchi myTamagotchi;
        private System.Windows.Forms.Timer gameTimer; 

        // элементы управления
        private Label lblHungerValue;
        private Label lblHappinessValue;
        private Label lblEnergyValue;
        private Label lblStatusMessage;
        private Button btnFeed;
        private Button btnPlay;
        private Button btnSleepWake; 
        private PictureBox tamagotchiPictureBox; // PictureBox для Тамагочи

        // переменные для хранения изображений
        private Image[] idleFrames;         // покой: pokoi_1.png, pokoi_2.png
        private Image[] sleepFrames;        // сон: spit_1.png, spit_2.png
        private Image hungryImage;          // голод: golod.png
        private Image tiredImage;           // устал: ystal.png
        private Image boredImage;           // скучно: skuchno.png
        private Image playActionImage;      // играть igrat.png
        private Image ochenblohaImage;      // очень плохо ochenbloha.png

        private Image[] currentAnimationFrames;
        private int currentFrameIndex = 0;
        private int tickCounter = 0; // для обновления логики Тамагочи реже чем анимация

        public Form1()
        {
            InitializeProgrammaticComponents(); 
            LoadTamagotchiImages(); // загружаем изображения при старте

            myTamagotchi = new Tamagotchi();
            
            gameTimer = new System.Windows.Forms.Timer(); 
            gameTimer.Interval = 2000; // анимация будет обновляться каждые 2000мс
            gameTimer.Tick += GameTimer_Tick;
            
            // устанавливаем начальную анимацию (покой)
            SetAnimation(idleFrames);

            UpdateUI(); 
            gameTimer.Start(); 
        }

        // этот метод создает и настраивает все элементы управления программно
        private void InitializeProgrammaticComponents()
        {
            this.Text = "Мой Тамагочи";
            this.Size = new Size(400, 480);
            this.StartPosition = FormStartPosition.CenterScreen; 
            this.FormBorderStyle = FormBorderStyle.FixedSingle; 
            this.MaximizeBox = false; 
            this.MinimizeBox = false; 
            this.BackColor = Color.LightCyan; // фон формы

            // 1. PictureBox для тамагочи
            tamagotchiPictureBox = new PictureBox
            {
                Location = new Point(75, 20),
                Size = new Size(250, 200),
                SizeMode = PictureBoxSizeMode.Zoom, // масштабирует изображение по размеру PictureBox
                BackColor = Color.Transparent, // прозрачный фон
                Name = "tamagotchiPictureBox"
            };
            this.Controls.Add(tamagotchiPictureBox);

            // 2. дисплей для голода 
            lblHungerValue = new Label
            {
                Text = "Голод: 0",
                Location = new Point(30, 240),
                AutoSize = true, 
                Font = new Font("Segoe UI", 12F, FontStyle.Regular), 
                Name = "lblHungerValue",
                BackColor = Color.Cornsilk, 
                ForeColor = Color.DarkRed, 
                BorderStyle = BorderStyle.FixedSingle, 
                Padding = new Padding(5)
            };
            this.Controls.Add(lblHungerValue); 

            // 3. дисплей для счастья 
            lblHappinessValue = new Label
            {
                Text = "Счастье: 0",
                Location = new Point(30, 270),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                Name = "lblHappinessValue",
                BackColor = Color.LightGreen,
                ForeColor = Color.DarkGreen,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(5)
            };
            this.Controls.Add(lblHappinessValue);

            // 4. дисплей для энергии 
            lblEnergyValue = new Label
            {
                Text = "Энергия: 0",
                Location = new Point(30, 300),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                Name = "lblEnergyValue",
                BackColor = Color.LightBlue,
                ForeColor = Color.DarkBlue,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(5)
            };
            this.Controls.Add(lblEnergyValue);

            // 5. дисплей для статусного сообщения
            lblStatusMessage = new Label
            {
                Text = "Привет! Я Тамагочи!",
                Location = new Point(30, 340),
                Size = new Size(this.ClientSize.Width - 60, 30), 
                TextAlign = ContentAlignment.MiddleCenter, 
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Name = "lblStatusMessage",
                BackColor = Color.WhiteSmoke, 
                ForeColor = Color.Black 
            };
            this.Controls.Add(lblStatusMessage);

            // 6. кнопки действий
            int buttonTop = 390; // Y
            int buttonWidth = 100;
            int buttonHeight = 40;
            int buttonSpacing = 10;
            int startX = (this.ClientSize.Width - (buttonWidth * 3 + buttonSpacing * 2)) / 2; 

            // нопка кормить
            btnFeed = new Button
            {
                Text = "Кормить",
                Location = new Point(startX, buttonTop),
                Size = new Size(buttonWidth, buttonHeight),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Name = "btnFeed",
                BackColor = Color.Orange, 
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat 
            };
            btnFeed.FlatAppearance.BorderColor = Color.DarkOrange; 
            btnFeed.FlatAppearance.BorderSize = 1; 
            btnFeed.Click += BtnFeed_Click; 
            this.Controls.Add(btnFeed);

            // кнопка играть
            btnPlay = new Button
            {
                Text = "Играть",
                Location = new Point(startX + buttonWidth + buttonSpacing, buttonTop),
                Size = new Size(buttonWidth, buttonHeight),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Name = "btnPlay",
                BackColor = Color.DeepSkyBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnPlay.FlatAppearance.BorderColor = Color.DodgerBlue;
            btnPlay.FlatAppearance.BorderSize = 1;
            btnPlay.Click += BtnPlay_Click;
            this.Controls.Add(btnPlay);

            // кнопка спать/проснуться
            btnSleepWake = new Button
            {
                Text = "Спать", 
                Location = new Point(startX + (buttonWidth + buttonSpacing) * 2, buttonTop),
                Size = new Size(buttonWidth, buttonHeight),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Name = "btnSleepWake",
                BackColor = Color.MediumPurple,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSleepWake.FlatAppearance.BorderColor = Color.DarkSlateBlue;
            btnSleepWake.FlatAppearance.BorderSize = 1;
            btnSleepWake.Click += BtnSleepWake_Click;
            this.Controls.Add(btnSleepWake);
        }

       

        // метод для безопасной загрузки изображения
        private Image LoadImage(string path)
        {
            if (File.Exists(path))
            {
                try
                {
                    // использую FromStream для предотвращения блокировки файла
                    using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    {
                        return Image.FromStream(fs);
                    }
                }
                catch (Exception ex)
                {
                    // выводится сообщение об ошибке в консоль если файл не загружается
                    Console.WriteLine($"Ошибка загрузки изображения '{path}': {ex.Message}");
                    return null; // возвращаеься null если загрузка не удалась
                }
            }
            else
            {
                Console.WriteLine($"Файл изображения не найден: {path}");
                return null; // файл не существует
            }
        }

        // метод для загрузки всех изображений тамагочи
        private void LoadTamagotchiImages()
        {
            string imagePath = Path.Combine(Application.StartupPath, "Images");

            // загрузка кадров для состояния покоя (idle)
            idleFrames = new Image[2];
            idleFrames[0] = LoadImage(Path.Combine(imagePath, "pokoi_1.png"));
            idleFrames[1] = LoadImage(Path.Combine(imagePath, "pokoi_2.png"));

            // загрузка кадров для состояния сна
           sleepFrames = new Image[1];
            sleepFrames[0] = LoadImage(Path.Combine(imagePath, "spit.png")); 
         
          
            
            // загрузка одиночных изображений для других состояний
            hungryImage = LoadImage(Path.Combine(imagePath, "golod.png"));   
            boredImage = LoadImage(Path.Combine(imagePath, "skuchno.png")); 
            tiredImage = LoadImage(Path.Combine(imagePath, "ystal.png")); 
            ochenblohaImage = LoadImage(Path.Combine(imagePath, "ochenbploha.png")); 
            playActionImage = LoadImage(Path.Combine(imagePath, "igrat.png")); 
        }

        // метод для установки текущей анимации 
        private void SetAnimation(Image[] frames)
        {
            if (frames != null && frames.Length > 0)
            {
                // меняем, только если анимация новая чтобы не сбрасывать индекс
                if (currentAnimationFrames != frames)
                {
                    currentAnimationFrames = frames;
                    currentFrameIndex = 0; // сбрасываем индекс кадра при смене анимации
                }
            } else {
                // если передан null или пустой массив сбрасываем анимацию
                currentAnimationFrames = null;
                currentFrameIndex = 0;
                tamagotchiPictureBox.Image = null; // убираем картинку
            }
        }
        
        // метод для установки одиночного изображения (для статичных состояний) 
        private void SetStaticImage(Image image)
        {
            currentAnimationFrames = null; // сбрасываем анимацию 
            currentFrameIndex = 0;
            tamagotchiPictureBox.Image = image; // устанавливаем статическое изображение 
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            // обновление анимации (если текущее состояние - анимация)
            if (currentAnimationFrames != null && currentAnimationFrames.Length > 0)
            {
                // меняется кадр анимации
                tamagotchiPictureBox.Image = currentAnimationFrames[currentFrameIndex];
                currentFrameIndex = (currentFrameIndex + 1) % currentAnimationFrames.Length;
            }
            // else: currentAnimationFrames == null установлено статическое изображение и оно не меняется по таймеру (устанавливается в UpdateUI).

            // обновление логики тамагочи (раз в секунду - каждый 4-й тик)
            tickCounter++;
            if (tickCounter >= 4) // 2000ms * 4 = 8000ms = 8 секунд
            {
                string status = myTamagotchi.Tick(); 
                lblStatusMessage.Text = status; 
                UpdateUI(); // обновляем UI и картинку
                tickCounter = 0; // сбрасываем счетчик
            }
        }

        private void BtnFeed_Click(object sender, EventArgs e)
        {
            lblStatusMessage.Text = myTamagotchi.Feed();
            UpdateUI(); // обновляем UI чтобы картинка могла смениться если надо
        }

        private void BtnPlay_Click(object sender, EventArgs e)
        {
            lblStatusMessage.Text = myTamagotchi.Play();
            UpdateUI(); // обновляем UI
        }

        private void BtnSleepWake_Click(object sender, EventArgs e)
        {
            if (myTamagotchi.IsSleeping)
            {
                lblStatusMessage.Text = myTamagotchi.WakeUp();
            }
            else
            {
                lblStatusMessage.Text = myTamagotchi.Sleep();
            }
            UpdateUI(); // обновляем UI
        }

        private void UpdateUI()
        {
            lblHungerValue.Text = $"Голод: {myTamagotchi.Hunger}";
            lblHappinessValue.Text = $"Счастье: {myTamagotchi.Happiness}";
            lblEnergyValue.Text = $"Энергия: {myTamagotchi.Energy}";

            // кнопки доступны только если тамагочи не спит
            btnFeed.Enabled = !myTamagotchi.IsSleeping;
            btnPlay.Enabled = !myTamagotchi.IsSleeping;
            
            // меняем текст кнопки "Спать/Проснуться"
            btnSleepWake.Text = myTamagotchi.IsSleeping ? "Разбудить" : "Спать";

            // приоритет состояний: от наиболее критичного к общему
           
            if (myTamagotchi.Energy == 0 && myTamagotchi.Hunger == 0 && myTamagotchi.Happiness == 0 && ochenblohaImage != null) 
            {
              SetStaticImage(ochenblohaImage);
            }// очень плохо
            
            else if (myTamagotchi.IsSleeping)
            {
                SetAnimation(sleepFrames); // анимация сна
            }
            else if (myTamagotchi.Hunger <= 15 && hungryImage != null) // голод 
            {
                SetStaticImage(hungryImage); // Статичное изображение голода
            }
            else if (myTamagotchi.Happiness <= 0 && boredImage != null) // скучно 
            {
                SetStaticImage(boredImage); // статичное изображение скуки
            }
            else if (myTamagotchi.Energy <= 15 && tiredImage != null) // устал
            {
                SetStaticImage(tiredImage); // статичное изображение усталости
            }
            else if (myTamagotchi.Happiness < 50 && playActionImage != null)
            {
                SetStaticImage(playActionImage);
            }
            else
            {
                // по умолчанию анимация покоя если никакое другое состояние не активировано
                SetAnimation(idleFrames); 
            }
        }
    }
}
