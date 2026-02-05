namespace Calculadora
{
    public partial class MainPage : ContentPage
    {
        float num1 = 0;
        string op = "";

        public MainPage()
        {
            InitializeComponent();
        }

        private void Boton_Presionado(object sender, EventArgs e)
        {
            var button = (Button)sender;
            string txt = button.Text;

            if (Display.Text == "0" && txt != ".")
                Display.Text = "";

            switch (txt)
            {
                case "C":
                    Display.Text = "0";
                    Auxiliar.Text = "";
                    num1 = 0;
                    op = "";
                    break;

                case "CE":
                    Display.Text = "0";
                    break;
                case "Borrar":
                    if(Display.Text.Length > 1)
                        Display.Text = Display.Text.Substring(0, Display.Text.Length - 1);
                    break;
                case ".":
                    if (!Display.Text.Contains("."))
                        Display.Text += ".";
                    break;

                case "+":
                case "-":
                case "*":
                case "/":
                    ProcesarOperacion(txt);
                    break;

                case "=":
                    Calcular();
                    Display.Text = num1.ToString();
                    Auxiliar.Text = "";
                    num1 = 0;
                    op = "";
                    break;

                default: 
                    Display.Text += txt;
                    break;
            }
        }

        // Esta funcion procesa la operacion cada vez que se presiona un boton de operacion

        private void ProcesarOperacion(string nuevaOp)
        {

            float valorActual = float.Parse(Display.Text);

            if (op == "")
            {
                num1 = valorActual;
            }
            else
            {
                Calcular(valorActual);
            }

            op = nuevaOp;
            Auxiliar.Text = num1.ToString() + " " + op;
            Display.Text = "0";
        }



        // Esta funcion va haciendo las operaciones acumuladas para que solo este el valor de las ya realizadas y el nuevo valor
        private void Calcular(float num2 = 0)
        {
            if (op == "")
                return;

            if (num2 == 0 && Display.Text != "0")
                num2 = float.Parse(Display.Text);
            
                switch (op)
                {
                    case "+":
                        num1 += num2;
                        break;
                    case "-":
                        num1 -= num2;
                        break;
                    case "*":
                        num1 *= num2;
                        break;
                    case "/":
                        if (num2 == 0)
                        {
                            Display.Text = "Operacion Invalida";
                            Auxiliar.Text = "";
                            num1 = 0;
                            op = "";
                            return;
                        }
                        num1 /= num2;
                        break;
                }
        }
    }
}
