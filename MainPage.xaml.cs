namespace _7btm
{
    public partial class MainPage : ContentPage
    {
        private bool bombilloEncendido = false;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnBotonClicked_Switch(object sender, EventArgs e)
        {
           
            bombilloEncendido = !bombilloEncendido;

            
            string nuevaImagen = bombilloEncendido switch
            {
                true => "encendido.png",
                false => "apagado.png"
            };

            Color colorFondo = bombilloEncendido switch
            {
                true => Color.FromArgb("#FFFDE7"), // 
                false => Colors.White
            };

            bombilloImage.Source = nuevaImagen;
           

            lblEstado.Text = bombilloEncendido ? "SISTEMA ACTIVO" : "SISTEMA APAGADO";
            lblEstado.TextColor = bombilloEncendido ? Colors.Orange : Colors.Gray;
            btnAccion.Text = bombilloEncendido ? "APAGAR" : "ENCENDER";

          
            await bombilloImage.ScaleTo(1.1, 100);
            await bombilloImage.ScaleTo(1.0, 100);
        }
    }
}
