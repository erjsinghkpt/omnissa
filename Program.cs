var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var todos = new List<Todo>
{
	new(1, "Learn ASP.NET Core", false)
};

app.MapGet("/todos", () => todos);

app.MapGet("/todos/{id:int}", (int id) =>
	todos.FirstOrDefault(todo => todo.Id == id) is Todo todo
		? Results.Ok(todo)
		: Results.NotFound());

app.MapPost("/todos", (CreateTodoRequest request) =>
{
	if (string.IsNullOrWhiteSpace(request.Title))
		return Results.BadRequest("Title is required.");

	var todo = new Todo(todos.Count == 0 ? 1 : todos.Max(item => item.Id) + 1, request.Title, false);
	todos.Add(todo);
	return Results.Created($"/todos/{todo.Id}", todo);
});

app.MapPut("/todos/{id:int}", (int id, UpdateTodoRequest request) =>
{
	var index = todos.FindIndex(todo => todo.Id == id);
	if (index == -1)
		return Results.NotFound();
	if (string.IsNullOrWhiteSpace(request.Title))
		return Results.BadRequest("Title is required.");

	var todo = new Todo(id, request.Title, request.IsComplete);
	todos[index] = todo;
	return Results.Ok(todo);
});

app.MapDelete("/todos/{id:int}", (int id) =>
	todos.RemoveAll(todo => todo.Id == id) == 0
		? Results.NotFound()
		: Results.NoContent());

app.Run();

public sealed record Todo(int Id, string Title, bool IsComplete);

public sealed record CreateTodoRequest(string Title);

public sealed record UpdateTodoRequest(string Title, bool IsComplete);
