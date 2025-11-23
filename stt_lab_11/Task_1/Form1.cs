using System;
using System.Drawing;
using System.Windows.Forms;

namespace EventPlayground
{
    // Custom EventArgs
    public class ColorChangedEventArgs : EventArgs
    {
        public Color SelectedColor { get; }
        public ColorChangedEventArgs(Color color)
        {
            SelectedColor = color;
        }
    }

    public class TextChangedEventArgs : EventArgs
    {
        public string NewText { get; }
        public TextChangedEventArgs(string text)
        {
            NewText = text;
        }
    }

    // Custom Delegates 
    public delegate void ColorChangedEventHandler(object sender, ColorChangedEventArgs e);
    public delegate void TextChangedEventHandler(object sender, TextChangedEventArgs e);

    public partial class Form1 : Form
    {
        // UI Elements
        private Label lblMessage;
        private ComboBox cmbColors;
        private Button btnChangeColor;
        private Button btnChangeText;

        // Custom events
        public event ColorChangedEventHandler ColorChangedEvent;
        public event TextChangedEventHandler TextChangedEvent;

        public Form1()
        {
            InitializeComponent();
            BuildUI();
            SubscribeEvents();
        }

        private void BuildUI()
        {
            this.Text = "EventPlayground - Task 1";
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

        private void SubscribeEvents()
        {
            ColorChangedEvent += OnColorChanged;
            TextChangedEvent += OnLabelTextChanged;
        }

        // Event publishers
        private void BtnChangeColor_Click(object sender, EventArgs e)
        {
            string selected = cmbColors.SelectedItem.ToString();
            Color newColor = selected switch
            {
                "Red" => Color.Red,
                "Green" => Color.Green,
                "Blue" => Color.Blue,
                _ => Color.Black
            };

            ColorChangedEvent?.Invoke(this, new ColorChangedEventArgs(newColor));
        }

        private void BtnChangeText_Click(object sender, EventArgs e)
        {
            string newText = "Updated at: " + DateTime.Now.ToString("G");
            TextChangedEvent?.Invoke(this, new TextChangedEventArgs(newText));
        }

        // Event subscribers
        private void OnColorChanged(object sender, ColorChangedEventArgs e)
        {
            lblMessage.ForeColor = e.SelectedColor;
        }

        private void OnLabelTextChanged(object sender, TextChangedEventArgs e)
        {
            lblMessage.Text = e.NewText;
        }
    }
}
