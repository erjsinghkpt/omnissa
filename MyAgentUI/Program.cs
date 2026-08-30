using MyAgentUI;

// Main UI entry point
var client = new PipeClient();
var app = new AgentUI(client);

await app.RunAsync();
