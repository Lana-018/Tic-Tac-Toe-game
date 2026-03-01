using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test.Resources
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        
        enPlayer Turn = enPlayer.Player1;
        stGameStatus GameStatus;
        struct stGameStatus
        {
            public enWinner Winner;
            public bool GameOver;
            public byte PlayCount;

        }
        enum enPlayer
        {
            Player1, Player2
        }
        enum enWinner
        {
            Player1, Player2, Draw, GameInProgress
        }
        void ChangeImage(Button btn)
        {
            if (btn.Tag.ToString() == "?" && GameStatus.GameOver!=true)
            {
                switch (Turn)
                {
                    case enPlayer.Player1:

                        btn.BackgroundImage = Image.FromFile(@"C:\Users\abdma\Downloads\x.png");
                        btn.Tag = "x";
                        Turn = enPlayer.Player2;
                        lbTurn.Text = "Player 2";
                        GameStatus.PlayCount++;
                        CheckWinner();
                        break;
                    case enPlayer.Player2:
                        btn.BackgroundImage = Image.FromFile(@"C:\Users\abdma\Downloads\o.png");
                        btn.Tag = "o";
                        Turn = enPlayer.Player1;
                        lbTurn.Text = "Player 1";
                        GameStatus.PlayCount++;
                        CheckWinner();
                        break;

                }
                
            }
            else   MessageBox.Show("Wrong choice!", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
           
        }
        
        void EndGame()
        {
            lbTurn.Text = "Game over!";
            switch (GameStatus.Winner)
            {
                case enWinner.Player1:
                    lbWinnerPlayer.Text = "Player 1";
                    break;
                case enWinner.Player2:
                    lbWinnerPlayer.Text = "Player 2";
                    break;
                case enWinner.Draw:
                    lbWinnerPlayer.Text = "Draw";
                    break;
                 default:
                    lbWinnerPlayer.Text = "In Progress";
                    break;
            }
            MessageBox.Show("Game over!", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        bool CheckValues(Button btn1,Button btn2,Button btn3)
        {
            if (btn1.Tag.ToString()!="?"&&btn1.Tag == btn2.Tag && btn2.Tag == btn3.Tag)
            {
                btn1.BackColor = Color.LightGreen;
                btn2.BackColor = Color.LightGreen;
                btn3.BackColor = Color.LightGreen;

                if (btn1.Tag.ToString()=="x")
                {
                    lbWinnerPlayer.Text = "Player 1";
                    GameStatus.Winner = enWinner.Player1;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }
                else
                {
                    lbWinnerPlayer.Text = "Player 2";
                    GameStatus.Winner = enWinner.Player2;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }
            }
            if (GameStatus.PlayCount == 9 && GameStatus.Winner==enWinner.GameInProgress)
            {
                GameStatus.GameOver = true;
                GameStatus.Winner = enWinner.Draw;
                EndGame();
            }
            GameStatus.GameOver = false;
            return false;
        }
        void CheckWinner()
        {
            if (CheckValues(btn00, btn01, btn02))
                return;

            if (CheckValues(btn03, btn04, btn05))
                return;
            if (CheckValues(btn06,btn07,btn08))
                return;

            if (CheckValues(btn00, btn03, btn06))
                return;

            if (CheckValues(btn01,btn04,btn07))
                return;

            if (CheckValues(btn02, btn05, btn08))
                return;

            if (CheckValues(btn00,btn04,btn08))
                return;
            if (CheckValues(btn02,btn04,btn06))
                return;
          
        }
       
        private void Form2_Load(object sender, EventArgs e)
        {
            lbTurn.Text = "Player 1";
            lbWinnerPlayer.Text = "In Progress";
            GameStatus.Winner = enWinner.GameInProgress;
        }
        void ResetButton(Button btn)
        {
            btn.Tag = "?";
            btn.BackgroundImage = Properties.Resources.qm;
            btn.BackColor = Color.WhiteSmoke;
        }
        void ReastartGame()
        {
          ResetButton(btn00);
          ResetButton(btn01);
          ResetButton(btn02);
          ResetButton(btn03);
          ResetButton(btn04);
          ResetButton(btn05);
          ResetButton(btn06);
          ResetButton(btn07);
          ResetButton(btn08);

            Turn = enPlayer.Player1;
            lbTurn.Text = "Player 1";
            lbWinnerPlayer.Text = "In Progress";
            GameStatus.Winner = enWinner.GameInProgress;
            GameStatus.PlayCount = 0;
            GameStatus.GameOver = false;
        }
        private void btnRestartGame_Click(object sender, EventArgs e)
        {
            ReastartGame();
        }

        private void Form2_Paint_1(object sender, PaintEventArgs e)
        {
            Color MidnightBlue = Color.FromArgb(25, 25, 112);

            Pen Pen = new Pen(MidnightBlue);
            Pen.Width = 7;

            Pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            Pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            e.Graphics.DrawLine(Pen, 280,320, 700, 320);
            e.Graphics.DrawLine(Pen, 280, 230, 700, 230);
            e.Graphics.DrawLine(Pen, 415, 150, 415, 400);
            e.Graphics.DrawLine(Pen, 560, 150, 560, 400);
        }

        private void button_click(object sender, EventArgs e)
        {
            ChangeImage((Button)sender);
        }
    }
}
