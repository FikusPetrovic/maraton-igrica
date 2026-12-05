using Godot;
using System;

public partial class MainMenuGUI : Control
{
	[Export] public Control mainPage;
    [Export] public Control optionsPage;
    [Export] public Control changeSkinPage;
    [Export] public Control startGamePage;
    private Autoload.RunLength rl;

    public override void _Ready()
	{
        ChangeToMain();
	}



	public void ChangeToMain()
	{
		mainPage.Show();
		optionsPage.Hide();
		changeSkinPage.Hide();
        startGamePage.Hide();

    }

    public void ChangeToOptions()
    {
        mainPage.Hide();
        optionsPage.Show();
        changeSkinPage.Hide();
        startGamePage.Hide();
    }

    public void ChangeToSkin()
    {
        mainPage.Hide();
        optionsPage.Hide();
        changeSkinPage.Show();
        startGamePage.Hide();
    }
    public void ChangeToStartGame()
    {
        mainPage.Hide();
        optionsPage.Hide();
        changeSkinPage.Hide();
        startGamePage.Show();
    }

    public void StartGame()
    {
        Autoload.Instance.runLength = rl;
        GetTree().ChangeSceneToFile("res://Scene/testScena.tscn");

    }

    public void MaratonSajt()
    {
        OS.ShellOpen("https://bgdmarathon.org/");
    }


    public void SkinSelect()
    {
        //CHANGE SKINS LOGIC
        ChangeToMain();
    }

    public void ExitGame()
    {
        GetTree().Quit();
    }


    public void SelectPolumaraton()
    {
        rl = Autoload.RunLength.Polumaraton;
        //sprite pokazi
    }
    public void SelectMaraton()
    {
        rl = Autoload.RunLength.Maraton;
        //sprite pokazi
    }
    public void SelectEndless()
    {
        rl = Autoload.RunLength.Endless;
        //sprite pokazi
    }


    public override void _Process(double delta)
	{

	}
}
