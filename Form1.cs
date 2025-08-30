using Memory_Game.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Memory_Game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private static readonly Image EmptyStarImage = Resources.Empty_Star;
        private static readonly Image StarImage = Resources.Star;
        private static readonly Image BoxImage = Resources.Box;
        private static readonly Image BlueCircleImage = Resources.BlueCircle;
        private static readonly Image YellowTriangleImage = Resources.YellowTriangle;
        private static readonly Image PurpleStarImage = Resources.PurpleStar;
        private static readonly Image ShapeCombination1Image = Resources.ShapeCombination1;
        private static readonly Image ShapeCombination2Image = Resources.ShapeCombination2;
        private static readonly Image Emoji1 = Image.FromFile(@"C:\Users\j7664\OneDrive\Pictures\Emoji1.png");
        private static readonly Image Emoji2 = Image.FromFile(@"C:\Users\j7664\OneDrive\Pictures\Emoji2.png");
        private static readonly Image Emoji3 = Image.FromFile(@"C:\Users\j7664\OneDrive\Pictures\Emoji3.png");
        private static readonly Image Emoji4 = Image.FromFile(@"C:\Users\j7664\OneDrive\Pictures\Emoji4.png");
        private static readonly Image Emoji5 = Image.FromFile(@"C:\Users\j7664\OneDrive\Pictures\Emoji5.png");
        private static readonly Image Num1 = Image.FromFile(@"C:\Users\j7664\OneDrive\Pictures\Num1.png");
        private static readonly Image Num2 = Image.FromFile(@"C:\Users\j7664\OneDrive\Pictures\Num2.png");
        private static readonly Image Num3 = Image.FromFile(@"C:\Users\j7664\OneDrive\Pictures\Num3.png");
        private static readonly Image Num4 = Image.FromFile(@"C:\Users\j7664\OneDrive\Pictures\Num4.png");
        private static readonly Image Num5 = Image.FromFile(@"C:\Users\j7664\OneDrive\Pictures\Num5.png");
        private static readonly Image Cat = Image.FromFile(@"C:\Users\j7664\Downloads\Cat.png");
        private static readonly Image Dog = Image.FromFile(@"C:\Users\j7664\Downloads\Dog.png");
        private static readonly Image Kanari = Image.FromFile(@"C:\Users\j7664\Downloads\Kanari.png");
        private static readonly Image Pinguin = Image.FromFile(@"C:\Users\j7664\Downloads\Pinguin.png");
        private static readonly Image Shark = Image.FromFile(@"C:\Users\j7664\Downloads\Shark.png");
        private void SetRoundedCornersToForm()
        {
            int radius = 30; // نصف قطر الزوايا الدائرية
            GraphicsPath path = new GraphicsPath();

            // إضافة مستطيل بزوايا دائرية إلى المسار
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(this.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(this.Width - radius, this.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, this.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();

            this.Region = new Region(path); // تعيين المنطقة المحددة للمسار
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Form1_AutoSizeChanged(object sender, EventArgs e)
        {
            SetRoundedCornersToForm();
        }

        private int Score = 0;
        TimeSpan time = new TimeSpan(0, 0, 0);
        TimeSpan time2 = new TimeSpan(0, 0, 1);
        private Random random = new Random();
        private Dictionary<Button, string> buttonCardMapping = new Dictionary<Button, string>();
        List<Button> buttons = new List<Button>(2);


        private void RestPictures(PictureBox pictureBox)
        {
            pictureBox.BackgroundImage = EmptyStarImage;
        }

        private void RestButton(Button button, string Char)
        {
            button.BackgroundImage = Resources.Box;
            button.Tag = Char;
        }

        private void RestartGame()
        {
            timer1.Stop();
            Score = 0;

            DisableAllButtons();

            RestPictures(pictureBox1);
            RestPictures(pictureBox2);
            RestPictures(pictureBox3);
            RestPictures(pictureBox4);
            RestPictures(pictureBox5);

            List<Button> allButtons = new List<Button>
            {
                button1, button2, button3, button4, button5,
                button6, button7, button8, button9, button10
            };

            List<string> cardValues = new List<string>
            {
                "1", "1", "2", "2", "3", "3", "4", "4", "5", "5"
            };

            Shuffle_Cards(allButtons, cardValues);
            Lab_Timer.Text = "00:00";
            Lab_Timer.ForeColor = Color.Black;
            NUD_Timer.Value = 1;
            CB_Speed.Text = "1x";
        }
        
        public void Shuffle_Cards(List<Button> allButtons, List<string> cardValues)
        {
            for (int i = cardValues.Count - 1; i > 0; i--)
            {
                int randomIndex = random.Next(0, i + 1);
                string temp = cardValues[i];
                cardValues[i] = cardValues[randomIndex];
                cardValues[randomIndex] = temp;
            }

            // Clear previous mapping and assign shuffled cards to buttons
            buttonCardMapping.Clear();
            for (int i = 0; i < allButtons.Count; i++)
            {
                buttonCardMapping[allButtons[i]] = cardValues[i];
                RestButton(allButtons[i], "?");
            }
        }
        private bool IsWin()
        {
            return Score == 10;
        }

        private void GetSpeed()
        {
            switch (CB_Speed.Text)
            {
                case "1x":
                    timer1.Interval = 1000;
                    break;
                case "1.5x":
                    timer1.Interval = 667;
                    break;
                case "2x":
                    timer1.Interval = 500;
                    break;
                case "2.5x":
                    timer1.Interval = 400;
                    break;
                case "3x":
                    timer1.Interval = 333;
                    break;
            }
        }

        private void UpdateStar()
        {
            switch (Score)
            {
                case 2:
                    pictureBox1.BackgroundImage = StarImage;
                    break;                       
                case 4:                          
                    pictureBox2.BackgroundImage = StarImage;
                    break;                       
                case 6:                          
                    pictureBox3.BackgroundImage = StarImage;
                    break;                       
                case 8:                          
                    pictureBox4.BackgroundImage = StarImage;
                    break;                       
                case 10:                         
                    pictureBox5.BackgroundImage = StarImage;
                    break;
            }
        }

        private void IsMatch()
        {
            if (buttons[0].Tag.ToString() == buttons[1].Tag.ToString())
            {
                Score += 2;
                UpdateStar();
            }
            else
            {
                RestButton(buttons[0], "?");
                RestButton(buttons[1], "?");
            }
        }

        private void DisableAllButtons()
        {
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
            button6.Enabled = false;
            button7.Enabled = false;
            button8.Enabled = false;
            button9.Enabled = false;
            button10.Enabled = false;
        }

        private void EnabledAllButtons()
        {
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;
            button6.Enabled = true;
            button7.Enabled = true;
            button8.Enabled = true;
            button9.Enabled = true;
            button10.Enabled = true;
        }

        private void EnableUnmatchedButtons()
        {
            List<Button> allButtons = new List<Button>
            {
                button1, button2, button3, button4, button5,
                button6, button7, button8, button9, button10
            };

            foreach (Button btn in allButtons)
            {
                if (btn.Tag.ToString() == "?")
                {
                    btn.Enabled = true;
                }
            }
        }

        private bool AllCardsMatched()
        {
            List<Button> allButtons = new List<Button>
            {
                button1, button2, button3, button4, button5,
                button6, button7, button8, button9, button10
            };

            foreach (Button btn in allButtons)
            {
                if (btn.Tag.ToString() == "?")
                {
                    return false;
                }
            }
            return true;
        }
        public void buttonBackgroundImage(Button button, Image image)
        {
            button.BackgroundImage= image;
        }
        private async void ChangeImage(Button button)
        {
            if (button.Tag.ToString() == "?")
            {
                buttons.Add(button);

                string cardValue = buttonCardMapping[button];
                button.Tag = cardValue;

                switch (cardValue)
                {
                    case "1":
                        switch(CB_GameType.Text)
                        {
                            case "Geometric":
                                buttonBackgroundImage(button, BlueCircleImage);
                                break;
                            case "Emoji":
                                buttonBackgroundImage(button, Emoji1);
                                break;
                            case "Numbers":
                                buttonBackgroundImage(button, Num1);
                                break;
                            case "Animals":
                                buttonBackgroundImage(button, Pinguin);
                                break;
                        }
                        break;
                    case "2":
                        switch (CB_GameType.Text)
                        {
                            case "Geometric":
                                buttonBackgroundImage(button,YellowTriangleImage);
                                break;
                            case "Emoji":

                                buttonBackgroundImage(button, Emoji2);
                                break;
                            case "Numbers":
                                buttonBackgroundImage(button, Num2);
                                break;
                            case "Animals":
                                buttonBackgroundImage(button, Cat);
                                break;
                        }
                        break;
                    case "3":
                        switch (CB_GameType.Text)
                        {
                            case "Geometric":
                                buttonBackgroundImage(button,PurpleStarImage);
                                break;
                            case "Emoji":
                                buttonBackgroundImage(button,Emoji3);
                                break;
                            case "Numbers":
                                buttonBackgroundImage(button, Num3);
                                break;
                            case "Animals":
                                buttonBackgroundImage(button, Dog);
                                break;
                        }
                        break;
                    case "4":
                        switch (CB_GameType.Text)
                        {
                            case "Geometric":
                                buttonBackgroundImage(button,ShapeCombination1Image);
                                break;
                            case "Emoji":
                                buttonBackgroundImage(button,Emoji4);
                                break;
                            case "Numbers":
                                buttonBackgroundImage(button, Num4);
                                break;
                            case "Animals":
                                buttonBackgroundImage(button, Kanari);
                                break;
                        }
                        break;
                    case "5":
                        switch (CB_GameType.Text)
                        {
                            case "Geometric":
                                buttonBackgroundImage(button, ShapeCombination2Image);
                                break;
                            case "Emoji":
                                buttonBackgroundImage(button,Emoji5);
                                break;
                            case "Numbers":
                                buttonBackgroundImage(button, Num5);
                                break;
                            case "Animals":
                                buttonBackgroundImage(button, Shark);
                                break;
                        }
                        break;
                }

                if (buttons.Count == 2)
                {
                    DisableAllButtons();

                    await Task.Delay(250); 
                    IsMatch();
                    buttons.Clear();

                    if (AllCardsMatched())
                    {
                        timer1.Stop();
                        MessageBox.Show("You won!", "Congratulations", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        EnableUnmatchedButtons();
                    }
                }
            }
            else
            {
                MessageBox.Show("Wrong Choice", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button_Click(object sender, EventArgs e)
        {
            ChangeImage((Button)sender);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            RestartGame();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            time = time.Subtract(time2);

            if (time.Seconds <= 10 && time.Minutes == 0)
                Lab_Timer.ForeColor = Color.Red;

            Lab_Timer.Text = time.Minutes.ToString("D2") + ":" + time.Seconds.ToString("D2");

            if (time.Minutes == 0 && time.Seconds == 0)
            {
                timer1.Stop();
                DisableAllButtons();
                if (AllCardsMatched())
                {
                    MessageBox.Show("You won!", "Congratulations", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("You lost!", "Time's up", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            EnabledAllButtons();
            time = new TimeSpan(0, Convert.ToInt32(NUD_Timer.Value), 0);
            Lab_Timer.Text = time.Minutes.ToString("D2") + ":" + time.Seconds.ToString("D2");
            GetSpeed();
            timer1.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CB_Speed.Text = "1x";
            CB_GameType.Text = "Geometric";
            RestartGame(); 
        }
    }
}