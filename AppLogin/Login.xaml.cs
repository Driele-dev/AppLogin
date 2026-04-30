namespace AppLogin;

public partial class Login : ContentPage
{
	public Login()
	{
		InitializeComponent();
	}

	private void Button_Clicked(object sender, EventArgs e)
	{
		try
		{
			List<DadosUsuario> usuarios = new List<DadosUsuario>()
			{
				new DadosUsuario()
				{
					Usuario = "jose",
					Senha = "123"
				},
				new DadosUsuario()
				{
					Usuario = "maria",
					Senha = "456"
				},
			};

			DadosUsuario dados_digitados = new DadosUsuario()
			{
				Usuario = txt_usuario.Text,
				Senha = txt_senha.Text
			};

			//LINQ
			if (usuarios.Any(i => dados_digitados.Usuario == i.Usuario && dados_digitados.Senha == i.Senha))
			{
				SecureStorage.Default.SetAsync("usuario", dados_digitados.Usuario);

				App.Current.MainPage = new Protegida();

            } else
			{
				throw new Exception("Usuário ou senha inválidos");
			}

		}
		catch (Exception ex)
		{
			DisplayAlertAsync("Ops", ex.Message, "Fechar");
		}
	}
}