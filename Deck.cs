using Godot;
using System;
using System.Collections.Generic;

public partial class Deck : Node2D
{
    private PackedScene cardScene = GD.Load<PackedScene>("res://card.tscn");
    //Card[] cards = new Card[54];
    Stack<Card> stock = new Stack<Card>();
    Stack<Card> upcard = new Stack<Card>();
    int count = 52;
    public override void _Ready()
    {
        GetViewport().PhysicsObjectPickingSort = true;
        GetViewport().PhysicsObjectPickingFirstOnly = true;
        GetNode<Label>("count").Text = count.ToString();
        base._Ready();
    }

    public Deck()
    {
        int c = 0; //color
        int v = 1; //value
        int x = 0;
        while(x<count)
        {
            stock.Push(new Card(c,v));
            v++;
            if(v>13)
            {
                v = 1;
                c++;
            }
            x++;
        }

        //stock = Shuffle(stock);
    }

    public void Shuffle()
    {
        stock = Shuffle(stock);
    }
    private Stack<Card> Shuffle(Stack<Card> stack)
    {
        Card[] array = stack.ToArray();
        Random.Shared.Shuffle(array);
        stack.Clear();
        foreach(Card card in array)
            stack.Push(card);
        return stack;
    }

    public void On_panel_gui_input(InputEvent @event)
    {
        if(@event is InputEventMouseButton mouseButton &&
            mouseButton.ButtonIndex == MouseButton.Left &&
            mouseButton.Pressed)
        {
            if(count>0)
            {
                foreach(Card c in GetNode("upcard").GetChildren())
                        c.Position = Vector2.Zero;

                int y = int.Parse(GetNode<Label>("%CardDraw").Text);
                for(int x = 0; x < y; x++)
                {
                    if(count>0)
                    {
                        count--;
                        GetNode<Label>("count").Text = count.ToString();
                        
                        Card newCard = cardScene.Instantiate<Card>();
                        newCard.Build(stock.Pop());
                        upcard.Push(newCard);
                        GetNode("upcard").AddChild(newCard);
                        newCard.Position = new Vector2(x*16,0); //Vector2.Zero;
                        if(count == 1)
                            GetNode<Sprite2D>("stock/card2").Visible = false;
                        else if(count <= 0)
                            GetNode<Sprite2D>("stock/card1").Visible = false; 
                    }
                }
            }
            else if (count == 0)
            {
                while(upcard.Count > 0)
                {
                    count++;
                    stock.Push(upcard.Pop());
                    GetNode("upcard").RemoveChild(GetNode("upcard").GetChild(0));
                }
                if(count > 1)
                    GetNode<Sprite2D>("stock/card2").Visible = true;
                if(count > 0)
                    GetNode<Sprite2D>("stock/card1").Visible = true;
                GetNode<Label>("count").Text = count.ToString();
            }
        }
    }

    public void Pop()
    {
        upcard.Pop();
    }
    public Card TakeCard(bool faceUp)
    {
        count--;
        GetNode<Label>("count").Text = count.ToString();
        Card newCard = cardScene.Instantiate<Card>();
        newCard.Build(stock.Pop(), faceUp);
        return newCard;
    }
}
