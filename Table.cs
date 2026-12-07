using Godot;
using System;

public partial class Table : Node2D
{
    public override void _Ready()
    {
        Deck deck = GetNode<Deck>("deck");
        deck.Shuffle();

        for(int x=1; x<=7; x++)
        {
            Panel column = GetNode<Panel>(x.ToString());
            for(int y=1; y<=x; y++)
            {
                Card newCard = deck.TakeCard(x==y);
                if(y == 1)
                    column.AddChild(newCard);
                else
                {
                    Card currentCard = column.GetChild<Card>(0);
                    for(int z = 2; z<y; z++)
                        if(currentCard.GetCard() is not null)
                            currentCard = currentCard.GetCard();
                            
                    currentCard.AddChild(newCard);
                }
                newCard.Reposition();
            }
        }
    }

    public void On_new_game_pressed()
    {
        GetTree().ReloadCurrentScene();
    }
    public void On_card_option_pressed()
    {
        if(GetNode<Label>("%CardDraw").Text == "3")
            GetNode<Label>("%CardDraw").Text = "1";
        else
            GetNode<Label>("%CardDraw").Text = "3";
    }
}
