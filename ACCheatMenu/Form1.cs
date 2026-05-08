using Microsoft.VisualBasic.Devices;
using Swed32;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Windows.Forms;

namespace ACCheatMenu
{
    public partial class Form1 : Form
    {
        Methods? m;
        Entity localPlayer = new Entity();
        List<Entity> entities = new List<Entity>();

        [DllImport("User32.dll")]
        static extern short GetAsyncKeyState(Keys vKey);

        public Form1()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.TransparencyKey = Color.Black;
            this.BackColor = Color.Black;
            this.TopMost = true;
            this.WindowState = FormWindowState.Maximized;
            this.ShowInTaskbar = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CheckForIllegalCrossThreadCalls = false;
            m = new Methods();
            if (m != null)
            {
                Thread thread = new Thread(Main) { IsBackground = true };
                thread.Start();
            }
        }

        void Main()
        {
            while (true)
            {
                localPlayer = m.ReadLocalPlayer();
                entities = m.ReadEntities(localPlayer);
                entities = entities.OrderBy(o => o.mag).ToList();

                m.InfAmmo(localPlayer);
                m.GodMode(localPlayer);
                

                if (GetAsyncKeyState(Keys.XButton1) < 0)
                {
                    if (entities.Count > 0)
                    {
                        foreach (var ent in entities)
                        {
                            if (ent.team != localPlayer.team)
                            {
                                var angles = m.CalcAngles(localPlayer, ent);
                                m.Aim(localPlayer, angles.X, angles.Y);
                                break;
                            }
                        }
                    }
                }
                this.Refresh();
                Thread.Sleep(5);
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen red = new Pen(Color.Red, 3);
            Pen green = new Pen(Color.Green, 3);


                    foreach (var ent in entities.ToList())
                    {
                        var wtsFeet = m.WorldToScreen(m.ReadMatrix(), ent.feet, this.Width, this.Height);
                        var wtsHead = m.WorldToScreen(m.ReadMatrix(), ent.head, this.Width, this.Height);

                        if (wtsFeet.X > 0)
                        {
                            if (localPlayer.team == ent.team)
                            {
                                g.DrawLine(green, new Point(Width / 2, Height), wtsFeet);
                                g.DrawRectangle(green, m.CalcRect(wtsFeet, wtsHead));
                            }
                            else
                            {
                                g.DrawLine(red, new Point(Width / 2, Height), wtsFeet);
                                g.DrawRectangle(red, m.CalcRect(wtsFeet, wtsHead));
                            }
                        }
                    }
               
        }
    }
}