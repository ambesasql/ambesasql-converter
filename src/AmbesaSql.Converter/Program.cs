using AmbesaSql.Converter.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<ConverterPanel>("#converter");

await builder.Build().RunAsync();
