using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace xox
{
    public partial class Form1 : Form
    {
        string player1 = "X";
        string player2 = "O";
        string currentPlayer = "X";
        bool oyunaktiflik = false;

        int sureP1 = 30;
        int sureP2 = 30;
        bool isP1turn = true;

        TcpClient client;
        TcpListener server;
        NetworkStream stream;

        bool isConnected = false;
        bool isServer = false;

        Button[] buttons;
        Button[] board;
        Random rnd = new Random();
        public Form1()
        {
            InitializeComponent();
            board=new Button[] {btn0,btn1,btn2,btn3,btn4,btn5,btn6,btn7,btn8};
            buttons = board;

            lblTimerP1.Text = sureP1.ToString();
            lblTimerP2.Text = sureP2.ToString();
            txtMyIP.Text = GetLocalIPAddress();

            foreach (var b in board) b.Text = "";

            ResetGameStateUI();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbGameMode.SelectedIndex = 0;
            cmbGameMode_SelectedIndexChanged(null, null);
        }
        public static string GetLocalIPAddress()
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                        return ip.ToString();
                }
            }
            catch { }
            return "127.0.0.1";
        }


        void ResetGameStateUI()
        {
            foreach(var b in board) { b.Text = "";b.Enabled = true; }
            sureP1 = 30; 
            sureP2 = 30;
            lblTimerP1.Text=sureP1.ToString();
            lblTimerP2.Text=sureP2.ToString();
            lblStatus.Text = "Durum: Hazır..";
            turnTimer.Enabled = false;
            oyunaktiflik = false;
            isP1turn=true;
            currentPlayer=rdbX.Checked ? "X" : "O";
        }

        private void BoardClick(object sender, EventArgs e)
        {
            if (!oyunaktiflik) return;
            Button btn= sender as Button;
            if (btn == null) return;
            if (btn.Text != "") return;

            btn.Text = currentPlayer;

            if (isConnected)
            {
                int index = Array.IndexOf(buttons, btn);
                SendMessage($"MOVE;{index};{currentPlayer}");
            }

            if (CheckWin(currentPlayer))
            {
                turnTimer.Enabled = false;
                lblStatus.Text = $"{currentPlayer} kazandı! 🎉";
                oyunaktiflik= false;
                return;
            }

            if (board.All(b => b.Text != ""))
            {
                turnTimer.Enabled = false;
                MessageBox.Show("Beraberlik.. 🕊️");
                lblStatus.Text = "Beraberlik.. 🕊️";
                oyunaktiflik = false;
                return;
            }

            SiraDegisim();

            if (cmbGameMode.SelectedItem.ToString() == "Player vs Computer" && !isP1turn && oyunaktiflik)
            {
                System.Threading.Tasks.Task.Delay(300).ContinueWith(_ =>
                {
                    this.Invoke(new Action(() =>
                    {
                        BotMove();
                    }));
                });
            }

        }

        void SiraDegisim()
        {
            isP1turn = !isP1turn;
            currentPlayer = isP1turn ? player1 : player2;
            lblStatus.Text = $"Sıra: Player ({currentPlayer})";
        }

        bool CheckWin(String oyuncu)
        {
            
            int[,] wins = new int[,]
            {
                {0,1,2},{3,4,5},{6,7,8},
                {0,5,6},{1,4,7},{2,3,8},
                {0,4,8},{2,4,6}
            };

            for (int i = 0; i < wins.GetLength(0); i++)
            {
                int a = wins[i, 0], b = wins[i, 1], c = wins[i, 2];
                if (board[a].Text == oyuncu &&
                    board[b].Text == oyuncu &&
                    board[c].Text == oyuncu) 
                    return true;
            }
            return false;
        }

        private void cmbGameMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbGameMode.SelectedItem.ToString() == "Online")
            {
                pnlOnline.Visible = true;
                txtMyIP.Text = GetLocalIPAddress();
            }
            else
            {
                pnlOnline.Visible = false;
            }
        }


        private void ClientConnected(IAsyncResult ar)
        {
            try
            {
                client = server.EndAcceptTcpClient(ar);
                stream = client.GetStream();
                isConnected = true;
                isServer = true;

                StartListening();

                MessageBox.Show("Karşı oyuncu bağlandı!");
            }
            catch { }
        }
        private void StartListening()
        {
            Task.Run(() =>
            {
                try
                {
                    while (true)
                    {
                        if (stream == null) continue;

                        byte[] buffer = new byte[256];
                        int bytes = stream.Read(buffer, 0, buffer.Length);
                        if (bytes <= 0) continue;

                        string message = Encoding.UTF8.GetString(buffer, 0, bytes);
                        ProcessNetworkMessage(message);
                    }
                }
                catch { }
            });
        }
        private void ProcessNetworkMessage(string msg)
        {
            this.Invoke(new Action(() =>
            {
                string[] parts = msg.Split(';');

                if (parts[0] == "MOVE")
                {
                    int index = int.Parse(parts[1]);
                    string symbol = parts[2];

                    buttons[index].Text = symbol;

                    // sıra değiş
                    isP1turn = !isP1turn;
                    currentPlayer = (currentPlayer == "X") ? "O" : "X";

                    turnTimer.Stop();
                    turnTimer.Start();
                }
            }));
        }
        private void SendMessage(string msg)
        {
            if (stream == null) return;

            byte[] data = Encoding.UTF8.GetBytes(msg);
            stream.Write(data, 0, data.Length);
        }

        private void ConnectCallback(IAsyncResult ar)
        {
            try
            {
                client.EndConnect(ar);
                stream = client.GetStream();
                isConnected = true;

                StartListening();

                MessageBox.Show("Rakibe bağlanıldı!");
            }
            catch { }
        }


        void BotMove()
        {
            var boslar = board.Where(b => b.Text == "").ToArray();
            if (boslar.Length == 0) return;
            var choice = boslar[rnd.Next(boslar.Length)];
            choice.PerformClick();
        }
        private void Cell_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (btn.Text != "") return;

            btn.Text = currentPlayer;

            if (CheckWin(currentPlayer))
            {
                turnTimer.Stop();
                MessageBox.Show($"{currentPlayer} kazandı!");
                return;
            }

            isP1turn = !isP1turn;

            currentPlayer = (currentPlayer == "X") ? "O" : "X";

            turnTimer.Stop();
            turnTimer.Start();
        }


        private void btnStart_Click(object sender, EventArgs e)
        {
            ResetGameStateUI();
            player1 =rdbX.Checked ? "X" : "O";
            player2=player1=="X" ? "O" : "X";
            currentPlayer = player1;
            oyunaktiflik = true;
            isP1turn = true;
            lblStatus.Text = $"Sira: Oyuncu ({currentPlayer})";
            turnTimer.Enabled = true;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetGameStateUI();
        }

        private void btnBonusP1_Click(object sender, EventArgs e)
        {
            sureP1 += 10;
            lblTimerP1.Text= sureP1.ToString();
        }

        private void btnBonusP2_Click(object sender, EventArgs e)
        {
            sureP2 += 10;
            lblTimerP2.Text = sureP2.ToString();
        }

        private void turnTimer_Tick(object sender, EventArgs e)
        {
            if (!oyunaktiflik) return;

            if (isP1turn)
            {
                sureP1--;
                lblTimerP1.Text = sureP1.ToString();
                if (sureP1 <= 0)
                {
                    turnTimer.Enabled = false;
                    MessageBox.Show("Oyuncu 1 süresi bitti..☠️  Oyuncu 2 kazandı.. 🎉");
                    lblStatus.Text = "Oyuncu 2 KAZANDI";
                    oyunaktiflik = false;
                }
            }
            else
            { 
                sureP2--;
                lblTimerP2.Text = sureP2.ToString();
                if (sureP2 <= 0)
                {
                    turnTimer.Enabled = false;
                    MessageBox.Show("Oyuncu 2 süreniz bitti..☠️  Oyuncu 1 kazandı.. 🎉");
                    lblStatus.Text =  "Oyuncu 1 KAZANDI";
                    oyunaktiflik = false; 
                }
            }
        }

        private void btnconnect_Click(object sender, EventArgs e)
        {
            try
            {
                int port = int.Parse(txtPort.Text);

                server = new TcpListener(IPAddress.Any, port);
                server.Start();
                server.BeginAcceptTcpClient(ClientConnected, null);

                client = new TcpClient();
                client.BeginConnect(txtOpponentIP.Text, port, ConnectCallback, null);

                MessageBox.Show("Bağlantı başlatıldı. Lütfen bekleyin...");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        
    }
}
