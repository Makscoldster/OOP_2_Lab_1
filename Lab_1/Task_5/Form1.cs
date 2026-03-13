using System;
using System.Drawing;
using System.Windows.Forms;
namespace Task_5
{
    public partial class Form1 : Form
    {
        // Делегат для дій кнопок
        private delegate void ButtonAction();

        // Події для кожної дії
        private event ButtonAction OnTransparencyAction;
        private event ButtonAction OnColorAction;
        private event ButtonAction OnHelloWorldAction;

        // Індекс поточного кольору фону
        private int _colorIndex = 0;
        private readonly Color[] _bgColors = { Color.LightGray, Color.Yellow, Color.LightGreen, Color.LightBlue };

        // Рівні прозорості
        private readonly double[] _opacityLevels = { 1.0, 0.85, 0.7, 0.55 };
        private int _opacityIndex = 0;

        public Form1()
        {
            InitializeComponent();
            SubscribeSuperButtonEvents();
        }

        // Підписка/відписка супермегакнопки на події залежно від чекбоксів
        private void SubscribeSuperButtonEvents()
        {
            // Прозорість
            OnTransparencyAction -= ChangeTransparency;
            if (chkTransparency.Checked)
                OnTransparencyAction += ChangeTransparency;

            // Колір тла
            OnColorAction -= ChangeBackgroundColor;
            if (chkColor.Checked)
                OnColorAction += ChangeBackgroundColor;

            // Hello World
            OnHelloWorldAction -= ShowHelloWorld;
            if (chkHello.Checked)
                OnHelloWorldAction += ShowHelloWorld;
        }
        // ── Дії кнопок ──────────────────────────────────────────────

        private void ChangeTransparency()
        {
            _opacityIndex = (_opacityIndex + 1) % _opacityLevels.Length;
            this.Opacity = _opacityLevels[_opacityIndex];
        }

        private void ChangeBackgroundColor()
        {
            _colorIndex = (_colorIndex + 1) % _bgColors.Length;
            this.BackColor = _bgColors[_colorIndex];
        }

        private void ShowHelloWorld()
        {
            MessageBox.Show("Hello, World!", "Привіт");
        }

        // ── Обробники звичайних кнопок ───────────────────────────────

        private void btnTransparency_Click(object sender, EventArgs e)
        {
            ChangeTransparency();
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            ChangeBackgroundColor();
        }

        private void btnHello_Click(object sender, EventArgs e)
        {
            ShowHelloWorld();
        }

        // ── Супермегакнопка ──────────────────────────────────────────
        // Тіло методу не містить розгалужень і явних викликів інших методів.
        // Виклики відбуваються через делегати-події.

        private void btnSetOfActions_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Я супермегакнопка,\nі цього мене не позбавиш!");
            OnTransparencyAction?.Invoke();
            OnColorAction?.Invoke();
            OnHelloWorldAction?.Invoke();
        }

        // ── Обробники чекбоксів ──────────────────────────────────────

        private void chkTransparency_CheckedChanged(object sender, EventArgs e)
        {
            SubscribeSuperButtonEvents();
        }

        private void chkColor_CheckedChanged(object sender, EventArgs e)
        {
            SubscribeSuperButtonEvents();
        }

        private void chkHello_CheckedChanged(object sender, EventArgs e)
        {
            SubscribeSuperButtonEvents();
        }
    }
}
