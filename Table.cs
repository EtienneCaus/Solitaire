using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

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

    public void AllOnFoundation()
    {
        List<Card> cards = new List<Card>();
        int count = 0;       
        for(int x = 1; x<=4; x++)
        {
            foreach(Card card in GetNode<Panel>("A"+x).GetChildren().OfType<Card>())
            {
                cards.Add(card);
                count++;
            }   
        }
        if(count == 52)
            Cascade(cards);
    }
    public void Cascade(List<Card> cards)
    {
        for (int i = 0; i < cards.Count; i++)
        {
            Card card = cards[i];
            float delay = 1 + i * 0.05f;
            card.Freeze(i);

            Tween t1 = CreateTween();
            t1.TweenInterval(delay);
            t1.TweenProperty(card, "offset_top", card.OffsetTop + (GD.Randf() * 250f), 0.5f)
            .SetTrans(Tween.TransitionType.Linear).SetEase(Tween.EaseType.Out);
            t1.Parallel().TweenProperty(card, "offset_left", card.OffsetLeft - (GD.Randf() * 200f), 0.5f)
            .SetTrans(Tween.TransitionType.Linear).SetEase(Tween.EaseType.Out);
            t1.Parallel().TweenProperty(card, "rotation", GD.Randf() * 4f - 2f, 0.5f);
        }
    }
}
