using System;
using System.Drawing;
using System.Windows.Forms;
namespace EventPlayground
{
    public class ColorEventArgs : EventArgs
    {
        public string ColorName { get; }
        public Color ColorValue { get; }

        public ColorEventArgs(string name, Color color)
        {
            ColorName = name;
            ColorValue = color;
        }
    }
    // Custom Delegate 
    public delegate void ColorEventHandler(object sender, ColorEventArgs e);

    public partial class Form1 : Form
    {
        // UI Controls
        private Label lblMessage = null!;
        private ComboBox cmbColors = null!;
        private Button btnChangeColor = null!;
        private Button btnChangeText = null!;

        // EVENTS
        public event ColorEventHandler? ColorChangedEvent;

        public Form1()
        {
            InitializeComponent();
            BuildUI();
            SubscribeEvents();
        }

        private void BuildUI()
        {
            this.Text = "EventPlayground - Task 2";
            this.Size = new Size(520, 180);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblMessage = new Label()
            {
                Text = "Welcome to Events Lab",
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(460, 30),
                Location = new Point(30, 20)
            };

            cmbColors = new ComboBox()
            {
                Location = new Point(30, 70),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbColors.Items.AddRange(new string[] { "Red", "Green", "Blue" });
            cmbColors.SelectedIndex = 0;

            btnChangeColor = new Button()
            {
                Text = "Change Color",
                Size = new Size(120, 30),
                Location = new Point(200, 68)
            };
            btnChangeColor.Click += BtnChangeColor_Click;

            btnChangeText = new Button()
            {
                Text = "Change Text",
                Size = new Size(120, 30),
                Location = new Point(340, 68)
            };
            btnChangeText.Click += BtnChangeText_Click;

            this.Controls.Add(lblMessage);
            this.Controls.Add(cmbColors);
            this.Controls.Add(btnChangeColor);
            this.Controls.Add(btnChangeText);
        }

        // MULTIPLE SUBSCRIBERS 
        private void SubscribeEvents()
        {
            ColorChangedEvent += UpdateLabelColor;   // 1st subscriber
            ColorChangedEvent += ShowNotification;   // 2nd subscriber
        }

        // EVENT PUBLISHER 
        private void BtnChangeColor_Click(object sender, EventArgs e)
        {
            string selectedName = cmbColors.SelectedItem.ToString()!;

            Color selectedColor = selectedName switch
            {
                "Red" => Color.Red,
                "Green" => Color.Green,
                "Blue" => Color.Blue,
                _ => Color.Black
            };

            // Raise event with custom EventArgs
            ColorChangedEvent?.Invoke(this, new ColorEventArgs(selectedName, selectedColor));
        }
        private void BtnChangeText_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "Updated at: " + DateTime.Now.ToString("G");
        }
        // SUBSCRIBERS 

        private void UpdateLabelColor(object sender, ColorEventArgs e)
        {
            lblMessage.ForeColor = e.ColorValue;
        }
        private void ShowNotification(object sender, ColorEventArgs e)
        {
            MessageBox.Show(
                $"You selected: {e.ColorName}",
                "Color Changed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
