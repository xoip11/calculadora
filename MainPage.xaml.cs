using System.Data;

namespace calculadora_basica
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        private string ultimoOperador = "";  
        private double valorAnterior = 0;   

        private void Numero_Clicked(object sender, EventArgs e)
        {
            var boton = (Button)sender;
            if (Pantalla.Text == "0")
                Pantalla.Text = boton.Text;
            else
                Pantalla.Text += boton.Text;
        }

        private void Operador_Clicked(object sender, EventArgs e)
        {
            var boton = (Button)sender;
            string texto = Pantalla.Text;

            if (string.IsNullOrEmpty(texto))
                return;

            char ultimo = texto[^1];

            if ("+-*/".Contains(ultimo))
                return;

           
            if (double.TryParse(texto, out double valor))
            {
                valorAnterior = valor;
                ultimoOperador = boton.Text;
            }

            Pantalla.Text += boton.Text;
        }

        private void Punto_Clicked(object sender, EventArgs e)
        {
            string texto = Pantalla.Text;
            string[] partes = texto.Split(new char[] { '+', '-', '*', '/' });
            string ultimaParte = partes[^1];

            if (!ultimaParte.Contains("."))
                Pantalla.Text += ".";
        }

        private void BorrarTodo_Clicked(object sender, EventArgs e)
        {
            Pantalla.Text = "0";
            valorAnterior = 0;
            ultimoOperador = "";
        }

        private void BorrarUltimo_Clicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Pantalla.Text) && Pantalla.Text.Length > 1)
                Pantalla.Text = Pantalla.Text.Substring(0, Pantalla.Text.Length - 1);
            else
                Pantalla.Text = "0";
        }

        
        private void Porcentaje_Clicked(object sender, EventArgs e)
        {
            if (double.TryParse(Pantalla.Text, out double valor))
            {
                double resultado = valor;
                if (!string.IsNullOrEmpty(ultimoOperador))
                {
                  
                    resultado = valorAnterior * (valor / 100);
                }
                Pantalla.Text = resultado.ToString();
            }
        }

        private async void Igual_Clicked(object sender, EventArgs e)
        {
            try
            {
                string expresion = Pantalla.Text.Replace("%", ""); 
                var resultado = new DataTable().Compute(expresion, null);
                Pantalla.Text = Convert.ToDouble(resultado).ToString();
                valorAnterior = Convert.ToDouble(resultado);
                ultimoOperador = "";
            }
            catch
            {
                await DisplayAlert("Error", "Expresión inválida.", "OK");
            }
        }
    }

}


