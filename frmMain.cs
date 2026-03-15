namespace DelegateStudy
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        // 計算ボタン(Calculate button)
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 計算メソッドの定義（Calculation methods）
            double Add(double a, double b) => a + b;
            double Sub(double a, double b) => a - b;
            double Mul(double a, double b) => a * b;
            double Div(double a, double b) => b != 0 ? a / b : 0;

            // delegateの割り当て（Assign the delgate）
            Func<double, double, double> calcMethod = null;
            if      (sender == btnAdd) calcMethod = Add;
            else if (sender == btnSub) calcMethod = Sub;
            else if (sender == btnMul) calcMethod = Mul;
            else if (sender == btnDiv) calcMethod = Div;

            // XY準備（Pepare XY）
            var x = double.Parse(txtX.Text);
            var y = double.Parse(txtY.Text);

            // delegateの実行（Execute the delegate）
            var ans = calcMethod(x, y);
            lblAns.Text = $" = {ans.ToString("f3")}";
        }
    }
}
