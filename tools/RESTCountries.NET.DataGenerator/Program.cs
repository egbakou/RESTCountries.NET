using RESTCountries.NET.DataGenerator;

return await GeneratorCommand
    .Create()
    .Parse(args)
    .InvokeAsync();
