using demoEP.Objects;
using System.Net.Http.Headers;

namespace demoEP
{
    public partial class Form1 : Form
    {
        List<BaseObject> objects = new();
        Player player;
        Marker marker;
        Enemy enemy;
        Random random = new Random();
        int bonusCount = 0;
        public Form1()
        {
            InitializeComponent();
            player = new Player(pbMain.Width / 2, pbMain.Height / 2, 0);
            player.OnOverlap += (p, obj) =>
            {
                txtLog.Text = $"[{DateTime.Now:HH:mm:ss:ff}] Игрок пересекся с {obj}\n" + txtLog.Text;
            };
            player.OnMarkerOverlap += (m) =>
            {
                objects.Remove(m);
                marker = null;
            };
            player.OnEnemyOverlap += (en) =>
            {
                objects.Remove(en);
                enemy = null;
                bonusCount += 1;
                txtBonus.Text = "Очки: " + bonusCount;
                var newX = random.Next(50, pbMain.Width - 50);
                var newY = random.Next(50, pbMain.Height - 50);
                objects.Add(new Enemy(newX, newY, 0));
            };
            enemy = new Enemy(random.Next(50, pbMain.Width - 50), random.Next(50, pbMain.Height - 50), 0);
            objects.Add(enemy);
            enemy = new Enemy(random.Next(50, pbMain.Width - 50), random.Next(50, pbMain.Height - 50), 0);
            objects.Add(enemy);
            objects.Add(player);
            txtBonus.Text = "Очки: " + bonusCount;
        }

        private void pbMain_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.White);

            updatePlayer();

            foreach(var obj in objects.ToList())
            {
                if (obj!=player && player.overlaps(obj, g))
                {
                    player.OverLap(obj);
                    obj.OverLap(player);
                }
            }

            foreach(var obj in objects)
            {
                g.Transform=obj.getTransform();
                obj.Render(g);
            }
        }

        private void updatePlayer()
        {
            if (marker != null)
            {
                float dx = marker.X - player.X;
                float dy = marker.Y - player.Y;

                float length = (float)Math.Sqrt(dx * dx + dy * dy);
                dx /= length;
                dy /= length;

                player.vX += dx * 0.5f;
                player.vY += dy * 0.5f;

                player.Angle = 90 - MathF.Atan2(player.vX, player.vY) * 180 / MathF.PI;
            }

            player.vX += -player.vX * 0.1f;
            player.vY += -player.vY * 0.1f;

            player.X += player.vX;
            player.Y += player.vY;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            updatePlayer();
            pbMain.Invalidate();
        }

        private void pbMain_MouseClick(object sender, MouseEventArgs e)
        {
            if (marker == null)
            {
                marker = new Marker(0, 0, 0);
                objects.Add(marker);
            }
            marker.X=e.X;
            marker.Y=e.Y;
        }
    }
}
