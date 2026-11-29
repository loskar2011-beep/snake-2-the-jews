using Godot;
using System.Collections.Generic;

//dawid ciągnie kisiowi xd

public partial class Main : Node2D
{
	[Export] public Texture2D Background;
	[Export] public Texture2D AppleTexture;
	[Export] public Texture2D SnakeHeadTexture;
	[Export] public Texture2D SnakeBodyTexture;
	const int Cell = 20;          
	const int GridW = 30;         
	const int GridH = 30;          

	List<Vector2I> snake = new();
	Queue<Vector2I> inputQueue = new();
	Vector2I dir = Vector2I.Right;
	Vector2I food;
	bool gameOver = false;
	RandomNumberGenerator rng = new();

	public override void _Ready()
	{
		rng.Randomize();
		GetNode<Timer>("MoveTimer").Timeout += OnMoveTick; 
		Reset();
	}

	void Reset()
	{
		snake.Clear();
		snake.Add(new Vector2I(10, 10));
		snake.Add(new Vector2I(9, 10));
		snake.Add(new Vector2I(8, 10));
		dir = Vector2I.Right;
		inputQueue.Clear();
		gameOver = false;
		SpawnFood();
		QueueRedraw();
	}

	void SpawnFood()
	{
		do { food = new Vector2I(rng.RandiRange(0, GridW - 1), rng.RandiRange(0, GridH - 1)); }
		while (snake.Contains(food));
	}

	public override void _Input(InputEvent @event)
{
	if (@event is not InputEventKey { Pressed: true, Echo: false } key) return;

	Vector2I? wanted = key.PhysicalKeycode switch
	{
		Key.W or Key.Up => Vector2I.Up,
		Key.S or Key.Down => Vector2I.Down,
		Key.A or Key.Left => Vector2I.Left,
		Key.D or Key.Right => Vector2I.Right,
		_ => null
	};

	if (wanted is Vector2I d)
	{
		// porównujemy z ostatnim zaplanowanym ruchem, nie z aktualnym
		Vector2I last = inputQueue.Count > 0 ? inputQueue.ToArray()[^1] : dir;
		if (d != last && d != -last && inputQueue.Count < 3)
			inputQueue.Enqueue(d);
	}

	if (gameOver && (key.PhysicalKeycode == Key.Space || key.PhysicalKeycode == Key.Enter))
		Reset();
}

	void OnMoveTick()
	{
		if (gameOver) return;

		if (inputQueue.Count > 0) dir = inputQueue.Dequeue();
		var head = snake[0] + dir;
		
		if (head.X < 0 || head.Y < 0 || head.X >= GridW || head.Y >= GridH || snake.Contains(head))
		{
			gameOver = true;
			QueueRedraw();
			return;
		}

		snake.Insert(0, head);
		if (head == food) SpawnFood();          
		else snake.RemoveAt(snake.Count - 1);   

		QueueRedraw();
	}

		public override void _Draw()
	{
		var boardRect = new Rect2(0, 0, GridW * Cell, GridH * Cell);

		if (Background != null)
			DrawTextureRect(Background, boardRect, false);
		else
			DrawRect(boardRect, new Color(0.1f, 0.1f, 0.1f));

		var foodRect = new Rect2(food * Cell, new Vector2(Cell, Cell));
		if (AppleTexture != null)
			DrawTextureRect(AppleTexture, foodRect, false);
		else
			DrawRect(foodRect, Colors.Red);

		
		for (int i = 0; i < snake.Count; i++)
		{
			var rect = new Rect2(snake[i] * Cell, new Vector2(Cell, Cell));
			Texture2D tex = (i == 0 && SnakeHeadTexture != null) ? SnakeHeadTexture : SnakeBodyTexture;

			if (tex != null)
				DrawTextureRect(tex, rect, false);
			else
				DrawRect(new Rect2(snake[i] * Cell, new Vector2(Cell - 1, Cell - 1)), Colors.LimeGreen);
		}

		if (gameOver)
			DrawString(ThemeDB.FallbackFont, new Vector2(20, 30), "Game over - spacja = restart", fontSize: 24);
	}
}
