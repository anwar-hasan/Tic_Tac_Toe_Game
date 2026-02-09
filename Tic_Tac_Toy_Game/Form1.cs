using Game_Tic_Tac_Toy.Properties;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Game_Tic_Tac_Toy
{



    public partial class frmStartGame : Form
    { 
      public  string PlayerName1;
        public string PlayerName2;


        public frmStartGame()
        {
            InitializeComponent();

        }
        public frmStartGame(string txt1, string txt2)
        {
            InitializeComponent();
            PlayerName1 = txt1; 
            PlayerName2= txt2;
        }
      
        enum enPlayer { player1, player2 };
        enum enWinner {  player1, player2 };
        enPlayer TurnPlayer=enPlayer.player1;
         stGameStatus GameStatus;
        struct stGameStatus
        {
            public enWinner Winner;
            public bool GameOver;
            public short PlayCount;
         }
        void Restart()
        {
            RestartButton(button1);
            RestartButton(button2);
            RestartButton(button3);
            RestartButton(button4);
            RestartButton(button5);
            RestartButton(button6);
            RestartButton(button7);
            RestartButton(button8);
            RestartButton(button9);
            lbResultWinner.Text = "In progress";
            lbPlayer.Text = PlayerName1;
            GameStatus.PlayCount = 0;
        }
         void EndGame()
        {
            switch (GameStatus.Winner)
            {
                case enWinner.player1:
                    lbResultWinner.Text = "  "+PlayerName1;

                    break;
                case enWinner.player2:
                    lbResultWinner.Text = "  "+PlayerName2;
                    break;
                default:
                    break;
            }
            MessageBox.Show("Game over. Enter Restart to play again","The end",MessageBoxButtons.OK,MessageBoxIcon.Information);
            Restart();
        }
        bool CheackValue(Button btn1, Button btn2, Button btn3)
        {
            if ((btn1.Tag.ToString() != "?") && (btn1.Tag.ToString() == btn2.Tag.ToString()) && (btn1.Tag.ToString() == btn3.Tag.ToString()))
            {
                 if (btn1.Tag.ToString() == "X")
                {
                    btn1.Image = Resources.winner_X;
                    btn2.Image = Resources.winner_X;
                    btn3.Image = Resources.winner_X;

                    GameStatus.Winner = enWinner.player1;
                    GameStatus.GameOver = true;
                   
                    EndGame();
                    return true;
                }
                else
                {
                    btn1.Image = Resources.Winner_O;
                    btn2.Image = Resources.Winner_O;
                    btn3.Image = Resources.Winner_O;
                    GameStatus.Winner = enWinner.player2;
                    GameStatus.GameOver = true;
                     EndGame();
                    return true;
                }
            }
             return false;
        }
        void CheackWinner()
        {
            // cheackRows
             //rows

            if (CheackValue(button1, button2, button3))
                return;
            if (CheackValue(button4, button5, button6))
                return;
            if (CheackValue(button7, button8, button9))
                return;
            //coulms
            if (CheackValue(button1, button4, button7))
                return;
            if (CheackValue(button2, button5, button8))
                return;
            if (CheackValue(button3, button6, button9))
                return;
            //koko
            if (CheackValue(button1, button5, button9))
                return;
            if (CheackValue(button3, button5, button7))
                return;
        }
         public void ChangeImage(Button btn)
        {
            if (btn.Tag.ToString() == "?")
            {
                switch (TurnPlayer)
                {
                    case enPlayer.player1:
                        btn.Image = Resources.Image_X;
                         TurnPlayer = enPlayer.player2;
                        btn.Tag = "X";
                        GameStatus.PlayCount++;
                        CheackWinner();
                        lbPlayer.Text = PlayerName2;
                        break;

                    case enPlayer.player2:
                        btn.Image = Resources.Image_O;
                        TurnPlayer = enPlayer.player1;
                        btn.Tag = "O";
                        GameStatus.PlayCount++;
                        CheackWinner();
                        lbPlayer.Text = PlayerName1;
                        break;

                }
            };
            if (GameStatus.PlayCount == 9)
            {
                MessageBox.Show("No Winner in this game", "Drow", MessageBoxButtons.OK);
                Restart();
            }
         }
          private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Pen pen = new Pen(Color.White, 6);
            short cellSize = 164;
            int offsetX = 493;
            int offsetY = 110;


            e.Graphics.DrawLine(pen, cellSize + offsetX, 0 + offsetY, cellSize + offsetX, 3 * cellSize + offsetY);
            e.Graphics.DrawLine(pen, 2 * cellSize + offsetX, 0 + offsetY, 2 * cellSize + offsetX, 3 * cellSize + offsetY);

            e.Graphics.DrawLine(pen, 0 + offsetX, cellSize + offsetY, 3 * cellSize + offsetX, cellSize + offsetY);
            e.Graphics.DrawLine(pen, 0 + offsetX, 2 * cellSize + offsetY, 3 * cellSize + offsetX, 2 * cellSize + offsetY);


        }
        void RestartButton(Button btn)
        {
            btn.Image = Resources.Image_quistion;
            btn.Tag = "?";
        }
        private void button_Click(object sender, EventArgs e)
        {
            ChangeImage((Button)sender);
        }
  
        private void btRestart_Click(object sender, EventArgs e)
        {

            Restart();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lbPlayer.Text = PlayerName1;
         }

        private void lbPlayer_Click(object sender, EventArgs e)
        {

        }
    }
}
