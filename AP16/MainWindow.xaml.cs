using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace AP16
{
    public partial class MainWindow : Window
    {
        // Variables for Binary Tree
        private int treeDepth = 0;
        private int treeCounter = 0;
        private const double lengthScale = 0.67;
        private const double deltaTheta = Math.PI / 6;

        // Variables for Snowflake
        private double distanceScale = 1.0 / 3;
        private double[] dTheta = new double[4] { 0, Math.PI / 3, -2 * Math.PI / 3, Math.PI / 3 };
        private Polyline snowflakePolyline = new Polyline();
        private Point snowflakePoint = new Point();
        private double snowflakeSize;
        private int snowflakeDepth = 0;
        private int snowflakeCounter = 0;

        public MainWindow()
        {
            InitializeComponent();

            // Initialize snowflake size
            double ysize = 0.8 * canvasSnowflake.Height / (Math.Sqrt(3) * 4 / 3);
            double xsize = 0.8 * canvasSnowflake.Width / 2;
            double size = 0;
            if (ysize < xsize)
                size = ysize;
            else
                size = xsize;
            snowflakeSize = 2 * size;

            snowflakePolyline.Stroke = Brushes.Blue;
        }

        #region Binary Tree Methods
        private void btnStartTree_Click(object sender, RoutedEventArgs e)
        {
            canvasTree.Children.Clear();
            tbLabelTree.Text = "";
            treeCounter = 0;
            treeDepth = 1;
            CompositionTarget.Rendering += StartTreeAnimation;
        }

        private void StartTreeAnimation(object sender, EventArgs e)
        {
            treeCounter += 1;
            if (treeCounter % 60 == 0)
            {
                DrawBinaryTree(canvasTree, treeDepth, new Point(canvasTree.Width / 2, 0.83 * canvasTree.Height), 0.2 * canvasTree.Width, -Math.PI / 2);
                string str = "Binary Tree – Depth = " + treeDepth.ToString();
                tbLabelTree.Text = str;
                treeDepth += 1;
                if (treeDepth > 10)
                {
                    tbLabelTree.Text = "Binary Tree – Depth = 10. Finished";
                    CompositionTarget.Rendering -= StartTreeAnimation;
                }
            }
        }

        private void DrawBinaryTree(Canvas canvas, int depth, Point pt, double length, double theta)
        {
            double x1 = pt.X + length * Math.Cos(theta);
            double y1 = pt.Y + length * Math.Sin(theta);
            Line line = new Line();
            line.Stroke = Brushes.Blue;
            line.X1 = pt.X;
            line.Y1 = pt.Y;
            line.X2 = x1;
            line.Y2 = y1;
            canvas.Children.Add(line);

            if (depth > 1)
            {
                DrawBinaryTree(canvas, depth - 1, new Point(x1, y1), length * lengthScale, theta + deltaTheta);
                DrawBinaryTree(canvas, depth - 1, new Point(x1, y1), length * lengthScale, theta - deltaTheta);
            }
        }
        #endregion

        #region Snowflake Methods
        private void btnStartSnowflake_Click(object sender, RoutedEventArgs e)
        {
            canvasSnowflake.Children.Clear();
            tbLabelSnowflake.Text = "";
            snowflakeCounter = 0;
            snowflakeDepth = 0;
            canvasSnowflake.Children.Add(snowflakePolyline);
            CompositionTarget.Rendering += StartSnowflakeAnimation;
        }

        private void StartSnowflakeAnimation(object sender, EventArgs e)
        {
            snowflakeCounter += 1;
            if (snowflakeCounter % 60 == 0)
            {
                snowflakePolyline.Points.Clear();
                DrawSnowFlake(canvasSnowflake, snowflakeSize, snowflakeDepth);
                string str = "Snow Flake - Depth = " + snowflakeDepth.ToString();
                tbLabelSnowflake.Text = str;
                snowflakeDepth += 1;
                if (snowflakeDepth > 5)
                {
                    tbLabelSnowflake.Text = "Snow Flake - Depth = 5. Finished";
                    CompositionTarget.Rendering -= StartSnowflakeAnimation;
                }
            }
        }

        private void SnowFlakeEdge(Canvas canvas, int depth, double theta, double distance)
        {
            Point pt = new Point();
            if (depth <= 0)
            {
                pt.X = snowflakePoint.X + distance * Math.Cos(theta);
                pt.Y = snowflakePoint.Y + distance * Math.Sin(theta);
                snowflakePolyline.Points.Add(pt);
                snowflakePoint = pt;
                return;
            }
            distance *= distanceScale;
            for (int j = 0; j < 4; j++)
            {
                theta += dTheta[j];
                SnowFlakeEdge(canvas, depth - 1, theta, distance);
            }
        }

        private void DrawSnowFlake(Canvas canvas, double length, int depth)
        {
            double xmid = canvas.Width / 2;
            double ymid = canvas.Height / 2;
            Point[] pta = new Point[4];
            pta[0] = new Point(xmid, ymid + length / 2 * Math.Sqrt(3) * 2 / 3);
            pta[1] = new Point(xmid + length / 2, ymid - length / 2 * Math.Sqrt(3) / 3);
            pta[2] = new Point(xmid - length / 2, ymid - length / 2 * Math.Sqrt(3) / 3);
            pta[3] = pta[0];
            snowflakePolyline.Points.Add(pta[0]);

            for (int j = 1; j < pta.Length; j++)
            {
                double x1 = pta[j - 1].X;
                double y1 = pta[j - 1].Y;
                double x2 = pta[j].X;
                double y2 = pta[j].Y;
                double dx = x2 - x1;
                double dy = y2 - y1;
                double theta = Math.Atan2(dy, dx);
                snowflakePoint = new Point(x1, y1);
                SnowFlakeEdge(canvas, depth, theta, length);
            }
        }
        #endregion
    }
}