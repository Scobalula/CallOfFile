// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using CallOfFile.CLI;
using Spectre.Console.Cli;

var app = new CommandApp<ConvertCommand>();
app.Configure(config => config.SetApplicationName("callfile"));
return app.Run(args);
