using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace APC
{
  
    [DesignTimeVisible(false)]
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            if ((!string.IsNullOrEmpty(R1.Text) &&
                !string.IsNullOrEmpty(R2.Text))

                && (!string.IsNullOrEmpty(Angulo1.Text) &&
                !string.IsNullOrEmpty(Angulo2.Text))

                && (!string.IsNullOrEmpty(Angulo3.Text) &&
                !string.IsNullOrEmpty(Angulo4.Text)))
            {

                var longitud1 = double.Parse(R1.Text);
                var longitud2 = double.Parse(R2.Text);
                var angulo1G = double.Parse(Angulo1.Text);
                var angulo2G = double.Parse(Angulo2.Text);
                var angulo3G = double.Parse(Angulo3.Text);
                var angulo4G = double.Parse(Angulo4.Text);

                var angulo1 = Math.PI * angulo1G;
                var angulo2 = Math.PI * angulo2G;
                var angulo3 = Math.PI * angulo3G;
                var angulo4 = Math.PI * angulo4G;

                var V1 = (1 / Math.Sin(angulo4 - angulo3));

                var V2 = (Math.Sin(angulo4));
                var V3 = -1 * (Math.Cos(angulo4));
                var V4 = -1 * (Math.Sin(angulo3));
                var V5 = (Math.Cos(angulo3));

                var V6 = -1 * (longitud1 * Math.Cos(angulo1)) - (longitud2 * Math.Cos(angulo2));
                var V7 = -1 * (longitud1 * Math.Sin(angulo1)) - (longitud2 * Math.Sin(angulo2));

                var V8 = (V2*V6) + (V3*V7);
                var V9 = (V4*V6) + (V5*V7);

                var V10 = V1 * V8;
                var V11 = V1 * V9;

                R3.Text = V10.ToString();
                R4.Text = V11.ToString();



                /*
                string comparacion = "";

                if (re < 18.5)
                {
                    comparacion = "Tienes bajo peso";
                }
                else if (imc >= 18.5 && imc <= 24.9)
                {
                    comparacion = "Tu peso es normal";
                }
                else if (imc >= 25 && imc <= 29.9)
                {
                    comparacion = "Tienes sobrepreso";
                }
                else
                {
                    comparacion = "Tienes obesidad, ¡Cuídate!";
                }

                DisplayAlert("Resultado", comparacion, "Ok");
                */
            }
            else
            {
                DisplayAlert("Datos erróneos",
                    "Por favor, llena toda la información",
                    "Ok");
            }

        }
    }
}