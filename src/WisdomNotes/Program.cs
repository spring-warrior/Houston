using WisdomNotes;

var storagePath = args.Length > 0 ? args[0] : null;
var app = ConsoleApp.CreateDefault(storagePath);
app.Run();
