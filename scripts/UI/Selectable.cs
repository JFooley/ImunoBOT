using System.Collections.Generic;
using Godot;

public class Selectable<T> {
	private List<List<T>> options;

	public Vector2I cursor;
	public T Selected { get; private set; }

	public Selectable(List<List<T>> options) {
		this.options = options;
		this.cursor = Vector2I.Zero;
		Selected = options[0][0];
	}

    public void SetCursor(int X, int Y) {
        cursor.X = X;
        cursor.Y = Y;
        Selected = options[Y][X];
    }
	public bool UpdateCursor(Vector2 input) {
        if (input == Vector2.Left) {
            cursor.X = Mathf.PosMod(cursor.X - 1, options[cursor.Y].Count);
            Selected = options[cursor.Y][cursor.X];
            return true;

        } else if (input == Vector2.Right) {
            cursor.X = Mathf.PosMod(cursor.X + 1, options[cursor.Y].Count);
            Selected = options[cursor.Y][cursor.X];
            return true;

        } else if (input == Vector2.Up) {
            cursor.Y = Mathf.PosMod(cursor.Y - 1, options.Count);
            cursor.X = Mathf.Clamp(cursor.X, 0, options[cursor.Y].Count - 1);
            Selected = options[cursor.Y][cursor.X];
            return true;

        } else if (input == Vector2.Down) {
            cursor.Y = Mathf.PosMod(cursor.Y + 1, options.Count);
            cursor.X = Mathf.Clamp(cursor.X, 0, options[cursor.Y].Count - 1);
            Selected = options[cursor.Y][cursor.X];
            return true;
        }

        return false;
    }
}
