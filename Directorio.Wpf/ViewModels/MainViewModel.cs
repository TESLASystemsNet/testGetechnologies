using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows; 
using System.Collections.Generic;

namespace Directorio.Wpf.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new System.Uri("http://localhost:5293/")
        };

        private string _nombre = string.Empty;
        private string _apellidoPaterno = string.Empty;
        private string? _apellidoMaterno;
        private string _identificacion = string.Empty;
        private string _mensaje = string.Empty;

        public string Nombre
        {
            get => _nombre;
            set { _nombre = value; OnPropertyChanged(); Validate(); }
        }

        public string ApellidoPaterno
        {
            get => _apellidoPaterno;
            set { _apellidoPaterno = value; OnPropertyChanged(); Validate(); }
        }

        public string? ApellidoMaterno
        {
            get => _apellidoMaterno;
            set { _apellidoMaterno = value; OnPropertyChanged(); }
        }

        public string Identificacion
        {
            get => _identificacion;
            set { _identificacion = value; OnPropertyChanged(); Validate(); }
        }

        public string Mensaje
        {
            get => _mensaje;
            set { _mensaje = value; OnPropertyChanged(); }
        }

        public bool PuedeGuardar { get; private set; }

        public ICommand GuardarCommand { get; }

        public MainViewModel()
        {
            GuardarCommand = new RelayCommand(async _ => await GuardarAsync(), _ => PuedeGuardar);
        }

        private void Validate()
        {
            var faltantes = new List<string>();

            if (string.IsNullOrWhiteSpace(Nombre))
                faltantes.Add("Nombre");

            if (string.IsNullOrWhiteSpace(ApellidoPaterno))
                faltantes.Add("Apellido Paterno");

            if (string.IsNullOrWhiteSpace(Identificacion))
                faltantes.Add("Identificación");

            if (faltantes.Count > 0)
            {
                PuedeGuardar = false;

                if (faltantes.Count == 1)
                    Mensaje = $"Falta: {faltantes[0]}";
                else
                    Mensaje = $"Faltan: {string.Join(", ", faltantes)}";
            }
            else
            {
                PuedeGuardar = true;
                Mensaje = string.Empty;
            }

            (GuardarCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }


        private async Task GuardarAsync()
        {
            var persona = new
            {
                id = 0,
                nombre = this.Nombre,
                apellidoPaterno = this.ApellidoPaterno,
                apellidoMaterno = this.ApellidoMaterno,
                identificacion = this.Identificacion
            };

            var response = await _httpClient.PostAsJsonAsync("api/DirectorioRestService/personas", persona);

            if (response.IsSuccessStatusCode)
            {
                Mensaje = string.Empty;

                MessageBox.Show(
                    Application.Current.MainWindow,
                    "Registro exitoso",
                    "Información",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                Nombre = string.Empty;
                ApellidoPaterno = string.Empty;
                ApellidoMaterno = string.Empty;
                Identificacion = string.Empty;

                Validate();
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Mensaje = $"Error: {error}";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}