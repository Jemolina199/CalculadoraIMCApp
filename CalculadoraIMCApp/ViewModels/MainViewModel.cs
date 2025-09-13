using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CalculadoraIMCApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        double peso;

        [ObservableProperty]
        double altura;

        [ObservableProperty]
        double resultadoIMC;

        [ObservableProperty]
        string rangoIMC;

        [RelayCommand]
        void CalcularIMC()
        {
            if (altura > 0)
            {
                ResultadoIMC = Math.Round(peso / (altura * altura), 2);
                RangoIMC = ObtenerRangoIMC(ResultadoIMC);
            }
        }

        string ObtenerRangoIMC(double imc)
        {
            if (imc < 18.5) return "Bajo peso";
            else if (imc < 24.9) return "Normal";
            else if (imc < 29.9) return "Sobrepeso";
            else return "Obesidad";
        }
    }
}