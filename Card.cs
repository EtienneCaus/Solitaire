using Godot;
using System.Collections.Generic;
using System.Linq;

/*enum Color
{
    SPADE,
    HEART,
    CLUB,
    DIAMOND,
    JOKER,
}*/

public partial class Card : Panel
{
    private int color, value;
    private bool playable = true, dragging, faceUp = true, jumped = false;
    private Vector2 position; //, offset;
    private float lastTapTime = 0f;
    private float suppressUntil = 0f;   

    public override void _Ready()
    {
        position = GlobalPosition;
        if(faceUp)
            GetNode<Sprite2D>("Sprite2D").RegionRect = new Rect2(64 * (value - 1), 88 * color, 64, 88);
        base._Ready();
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseButton &&
            mouseButton.ButtonIndex == MouseButton.Left && mouseButton.Pressed)
        {
            if (Time.GetTicksMsec() / 1000f < suppressUntil)
            {
                GetViewport().SetInputAsHandled();
                return;
            }

            if(!faceUp && GetCard() is null)
            {
                faceUp = true;
                mouseButton.Pressed = false;
                GetNode<Sprite2D>("Sprite2D").RegionRect = new Rect2(64 * (value - 1), 88 * color, 64, 88);
                return;
            }
            else if (faceUp && playable)
            {
                if(GetParent().GetParent() is Deck && GetParent().GetChild<Card>(-1) != this)
                    return;

                float now = Time.GetTicksMsec() / 1000f;
                bool isDoubleTap = (now - lastTapTime) < 0.3f;
                lastTapTime = now;
                //if(mouseButton.DoubleClick && color != 4) //Handles double click
                if (isDoubleTap && color != 4)
                {
                    AutoMove();
                    suppressUntil = Time.GetTicksMsec() / 1000f + 0.1f;
                    GetViewport().SetInputAsHandled();
                    return;
                }
                dragging = true;
                jumped = false;
                position = Position;
                //offset = GlobalPosition - GetGlobalMousePosition();
                ZIndex = 100; // Safe ZIndex so child cards don't overflow CanvasItemZMax
                GetViewport().SetInputAsHandled();
            }
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (!dragging) return;

        if (@event is InputEventMouseMotion)
        {
            //GlobalPosition = GetGlobalMousePosition() + offset;
            GlobalPosition += (@event as InputEventMouseMotion).Relative / GetViewport().GetCanvasTransform().Scale;
        }
        else if (@event is InputEventMouseButton mouseButton &&
                 mouseButton.ButtonIndex == MouseButton.Left && !mouseButton.Pressed)
        {
            dragging = false;
            ZIndex = 0;

            Vector2 mousePos = GetGlobalMousePosition();

            // Exclude self AND any child cards currently attached to this dragged stack!
            List<Control> targets = GetTree().GetNodesInGroup("field").OfType<Control>()
                .Concat(GetTree().GetNodesInGroup("piles").OfType<Control>())
                .Concat(GetTree().GetNodesInGroup("cards").OfType<Control>())
                .Where(c => c != this && !IsAncestorOf(c) && c.GetGlobalRect().HasPoint(mousePos))
                .ToList();

            foreach (Control panel in targets)
            {
                if (((panel.IsInGroup("field") && panel.GetChildCount() == 0) || (
                    panel.IsInGroup("piles") && ((panel.GetChildCount() == 0 && value == 1) || (
                    panel.GetChildCount() > 0 && panel.GetChild<Card>(-1).getColor() == color &&
                    panel.GetChild<Card>(-1).getValue() == value - 1)) && GetCard() is null)) && !jumped)
                {
                    jumped = true;
                    if (GetParent().GetParent() is Deck)
                        GetParent().GetParent<Deck>().Pop();

                    Reparent(panel, false);
                    Reposition();

                    GetTree().Root.GetNode<Table>("Table").AllOnFoundation();
                    break;
                }
                else if (panel is Card targetCard && targetCard.GetParent().GetParent() is not Deck &&
                    !targetCard.GetParent().IsInGroup("piles") && targetCard.faceUp is true &&
                    targetCard.GetCard() is null && (CheckJoker(targetCard) || 
                    targetCard.getColor() % 2 == 0 != (color % 2 == 0) &&
                    targetCard.getValue() == value + 1) && !jumped)
                {
                    jumped = true;
                    if (GetParent().GetParent() is Deck)
                        GetParent().GetParent<Deck>().Pop();

                    Reparent(targetCard, false);
                    targetCard.Reposition(); //Reposition();
                    break;
                }
            }

            //If the position doesn't change; brings back card to where it was
            if (!jumped)
                Position = position;
            jumped = false;
            RepositionAll();
        }
    }

    public int getColor() { return color; }
    public int getValue() { return value; }

    public Card()
    {
        color = 4;
        value = 3;
    }

    public Card(int color, int value)
    {
        this.color = color;
        this.value = value;
    }

    public void Build(Card card, bool faceUp = true)
    {
        this.color = card.getColor();
        this.value = card.getValue();
        this.faceUp = faceUp;
        if(!faceUp)
            GetNode<Sprite2D>("Sprite2D").RegionRect = new Rect2(128, 352, 64, 88);
    }

    public void Reposition()
    {
        if (GetParent() is not Card)
            Position = Vector2.Zero;
        else if(GetParent<Card>().faceUp)
            Position = new Vector2(0, 18);
        else
            Position = new Vector2(0, 9);
            
        GetCard()?.Reposition();
    }

    private void RepositionAll()
    {
        Panel panel;
        for(int x = 1; x <= 4; ++x)
        {
            panel = GetTree().Root.GetNode("Table").GetNode<Panel>("A"+x);
            if(panel.GetChildCount() > 0)
                foreach(Card card in panel.GetChildren())
                    card.Reposition();
        }
        
        for(int x = 1; x <= 7; ++x)
        {
            panel = GetTree().Root.GetNode("Table").GetNode<Panel>(x.ToString());
            if(panel.GetChildCount() > 0 && panel.GetChild(0) is Card)
                panel.GetChild<Card>(0).Reposition();
        }
    } 

    public Card GetCard()
    {
        foreach (Node child in GetChildren())
        {
            if (child is Card card)
                return card;
        }
        return null;
    }

    public void AutoMove()
    {
        for(int x = 1; x<=4; x++)
        {
            Panel panel = GetTree().Root.GetNode("Table").GetNode<Panel>("A"+x);
            if(panel.GetChildCount() == 0 && value == 1 || (
                panel.GetChildCount() > 0 && GetChildCount() <= 1 &&
                panel.GetChild<Card>(-1).getColor() == color &&
                panel.GetChild<Card>(-1).getValue() == value-1))
            {
                if (GetParent().GetParent() is Deck)
                    GetParent().GetParent<Deck>().Pop();
                Reparent(panel, false);
                Reposition();

                GetTree().Root.GetNode<Table>("Table").AllOnFoundation();
                return;
            }
        }
        for(int x = 1; x<=7; x++)
        {
            Panel panel = GetTree().Root.GetNode("Table").GetNode<Panel>(x.ToString());
            if(panel.GetChildCount() > 0)
            {
                Card topCard = panel.GetChild<Card>(0);
                while(topCard.GetCard() is not null)
                    topCard = topCard.GetCard();

                if(topCard.getColor() % 2 == 0 != (color % 2 == 0) &&
                    topCard.getValue() == value + 1 && topCard.faceUp == true)
                {
                    if (GetParent().GetParent() is Deck)
                            GetParent().GetParent<Deck>().Pop();
                    Reparent(topCard, false);
                    topCard.Reposition();
                    return;
                }
            }
            else if(panel.GetChildCount() == 0 && value == 13)
            {
                if (GetParent().GetParent() is Deck)
                    GetParent().GetParent<Deck>().Pop();
                Reparent(panel, false);
                Reposition();
                return;
            }
        }
        RepositionAll();
    }

    public void Freeze(int order = 0)
    {
        ZIndex += order;
        playable = false;
    }

    private bool CheckJoker(Card card)
    {
        if(color == 4)
        {
            if(card.getColor() == 4)
                return true;
            else
                return card.getColor() % 2 + 1 != value;
        }
        else
        {
            if(card.getColor() == 4)
            {
                if(card.getValue() == 1 && (color % 2 == 1))
                    return true;
                else if(card.getValue() == 2 && (color % 2 == 0))
                    return true;
            }
        }
        return false;
    }
}