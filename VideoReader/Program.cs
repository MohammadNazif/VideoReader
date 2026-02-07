using VideoReader.Models;
using VideoReader.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSingleton<FileStorageService>();
builder.Services.AddSingleton<QueueService>();
builder.Services.AddSingleton<VideoUploadService>();

builder.Services.AddHostedService<VideoProcessingWorker>();

var app = builder.Build();

app.MapControllers();
app.Run();
