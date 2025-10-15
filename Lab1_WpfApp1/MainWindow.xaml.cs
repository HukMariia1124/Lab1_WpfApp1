using Lab1_WpfApp1.Models;
using System.Reflection.Metadata;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab1_WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private SystemOfEquations currentSystem;
        private TTriangle currentTriangle;
        private TTrianglePrizm currentPrizm;

        public MainWindow()
        {
            InitializeComponent();
            currentSystem = new SystemOfEquations();
            txtSystemResult.Text = $"Система:\n{currentSystem}\n\n{currentSystem.Solve()}";
            txtA1.Text = currentSystem[0, 0].ToString();
            txtB1.Text = currentSystem[0, 1].ToString();
            txtC1.Text = currentSystem[0, 2].ToString();
            txtA2.Text = currentSystem[1, 0].ToString();
            txtB2.Text = currentSystem[1, 1].ToString();
            txtC2.Text = currentSystem[1, 2].ToString();

            currentTriangle = new TTriangle();
            UpdateTriangle();

            currentPrizm = new TTrianglePrizm();
            UpdatePrizm();
        }

        private void BtnSolveSystem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double a1 = double.Parse(txtA1.Text);
                double b1 = double.Parse(txtB1.Text);
                double c1 = double.Parse(txtC1.Text);
                double a2 = double.Parse(txtA2.Text);
                double b2 = double.Parse(txtB2.Text);
                double c2 = double.Parse(txtC2.Text);

                currentSystem = new SystemOfEquations(a1, b1, c1, a2, b2, c2);

                txtSystemResult.Text = $"Система:\n{currentSystem}\n\n{currentSystem.Solve()}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, введіть коректні числові значення для коефіцієнтів.",
                    "Помилка вводу", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCheckPoint_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double x = double.Parse(txtPointX.Text);
                double y = double.Parse(txtPointY.Text);

                txtPointResult.Text = currentSystem.Check((x, y));
                if (txtPointResult.Text=="Точка Є розв'язком системи!") txtPointResult.Foreground = Brushes.Green;
                else txtPointResult.Foreground = Brushes.Red;
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, введіть коректні числові значення для координат точки.",
                    "Помилка вводу", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        private void UpdateTriangle()
        {
            txtTriangleInfo.Text = currentTriangle.ToString();
            txtTriangleArea.Text = $"Площа: {currentTriangle.Area():F2}";
            txtTrianglePerimeter.Text = $"Периметр: {currentTriangle.Perimeter():F2}";
            txtSideA.Text = currentTriangle.A.ToString();
            txtSideB.Text = currentTriangle.B.ToString();
            txtSideC.Text = currentTriangle.C.ToString();
        }
        private void BtnCalculateTriangle_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int a = int.Parse(txtSideA.Text);
                int b = int.Parse(txtSideB.Text);
                int c = int.Parse(txtSideC.Text);

                currentTriangle = new TTriangle(a, b, c);

                txtTriangleInfo.Text = currentTriangle.ToString();
                txtTriangleArea.Text = $"Площа: {currentTriangle.Area():F2}";
                txtTrianglePerimeter.Text = $"Периметр: {currentTriangle.Perimeter():F2}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, введіть коректні цілі значення для сторін.",
                    "Помилка вводу", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void BtnTriangleСomparison_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                int a2 = int.Parse(txtSideA2.Text);
                int b2 = int.Parse(txtSideB2.Text);
                int c2 = int.Parse(txtSideC2.Text);

                TTriangle newTriangle = new TTriangle(a2, b2, c2);
                txtTrianglesEqual.Text = currentTriangle.Equals(newTriangle);
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, введіть коректні цілі значення для сторін.",
                    "Помилка вводу", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnTriangleFactor_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                int factor = int.Parse(txtTriangleFactor.Text);
                currentTriangle *= factor;
                txtTriangle.Text = currentTriangle.ToString();
                UpdateTriangle();
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, введіть коректні цілі значення для сторін.",
                    "Помилка вводу", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        private void UpdatePrizm()
        {
            txtPrizmInfo.Text = currentPrizm.ToString();
            txtPrizmVolume.Text = $"Об'єм: {currentPrizm.Volume():F2}";
            txtPrizmArea.Text = $"Площа: {currentPrizm.Area():F2}";
            txtPrizmPerimeter.Text = $"Периметр: {currentPrizm.Perimeter():F2}";
            txtPrizmSideA.Text = currentPrizm.A.ToString();
            txtPrizmSideB.Text = currentPrizm.B.ToString();
            txtPrizmSideC.Text = currentPrizm.C.ToString();
            txtPrizmSideH.Text = currentPrizm.H.ToString();
        }
        private void BtnCalculatePrizm_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int a = int.Parse(txtPrizmSideA.Text);
                int b = int.Parse(txtPrizmSideB.Text);
                int c = int.Parse(txtPrizmSideC.Text);
                int h = int.Parse(txtPrizmSideH.Text);

                currentPrizm = new TTrianglePrizm(a, b, c, h);

                txtPrizmInfo.Text = currentPrizm.ToString();
                txtPrizmVolume.Text = $"Об'єм: {currentPrizm.Volume():F2}";
                txtPrizmArea.Text = $"Площа: {currentPrizm.Area():F2}";
                txtPrizmPerimeter.Text = $"Периметр: {currentPrizm.Perimeter():F2}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, введіть коректні цілі значення для сторін.",
                    "Помилка вводу", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void BtnPrizmСomparison_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                int a2 = int.Parse(txtPrizmSideA2.Text);
                int b2 = int.Parse(txtPrizmSideB2.Text);
                int c2 = int.Parse(txtPrizmSideC2.Text);
                int h2 = int.Parse(txtPrizmSideH2.Text);

                TTrianglePrizm newPrizm = new TTrianglePrizm(a2, b2, c2, h2);
                txtPrizmsEqual.Text = currentPrizm.Equals(newPrizm);
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, введіть коректні цілі значення для сторін.",
                    "Помилка вводу", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnPrizmFactor_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                int factor = int.Parse(txtPrizmFactor.Text);
                currentPrizm *= factor;
                txtPrizm.Text = currentPrizm.ToString();
                UpdatePrizm();
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, введіть коректні цілі значення для сторін.",
                    "Помилка вводу", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
