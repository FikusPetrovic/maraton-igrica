using Godot;
using System;
using static System.Formats.Asn1.AsnWriter;
using System.Text.Json;

public partial class Leaderboard : Control
{
    [Export] public RichTextLabel leaderboardText;
    [Export] public Button nextPageButton;
    [Export] public Button prevPageButton;
    [Export] public Label pageCounter;

    public string filter;
    public int currentPage;


    //SVE STO JE POD KOMENTAROM TI IZMENI, TAKO DA NEMA ERRORA

    public override void _Ready()
    {
        prevPageButton.Hide();
        RefreshLeaderBoard();
    }

    public void RefreshLeaderBoard()
    {
        leaderboardText.Text = "";

        //////////// SLAVKANE ovde mi ucitaj json


        /*
        foreach (var entry in json) //ZA DODAVANJE SAMOG TEKSTA
        leaderboardText.AddText= $"|{entry.rank}| [b]{entry.nickname}[/b] | {entry.score}\n"; //nisam probao ovo [b] za boldovanje, vljd radi
        

        pageCounter.Text = $"{currentPage} / {page_count}"; //onaj brojac koji pokazuje dole na kojoj si stranici
         */

    }

    public void ChangeFilter(string newFilter)
    {
        filter = newFilter;
        RefreshLeaderBoard();
    }

    public void NextPage()
    {
        currentPage++;
        //if (currentPage == page_count)
        //  nextPageButton.Hide(); //ovu liniju ne diraj, samo iznad stavi pagecount

        prevPageButton.Show();
        RefreshLeaderBoard();
    }

    public void PrevPage()
    {
        currentPage--;
        if (currentPage == 0) //PRETPOSTAVLJAM da je prvi page 0, ako nije stavi 1 umesto 0
            prevPageButton.Hide();

        nextPageButton.Show();
        RefreshLeaderBoard();
    }
}
