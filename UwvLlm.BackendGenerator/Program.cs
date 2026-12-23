using gAPI.CodeGen.Backend.Models.Config;
using gAPI.Core.Helpers;
using UwvLlm.Infrastructure.Data.Entities;

var directory = new DirectoryInfo(AppContext.BaseDirectory);
while (directory != null && !File.Exists(Path.Combine(directory.FullName, "UwvLlm.slnx"))) directory = directory.Parent;
var root = directory?.FullName ?? throw new InvalidOperationException("UWV-LLM solution not found.");
var config = new BackendConfig(
    DbContextType: typeof(ApplicationDbContext),

    Shared_DtosDirectory: EnvironmentPathHelper.GetDirectory(root, @"UwvLlm.Shared.Public\Dtos"),
    Shared_DtosNamespace: "UwvLlm.Shared.Public.Dtos",
    Shared_DtosEnd: "",
    Shared_StateDtosDirectory: EnvironmentPathHelper.GetDirectory(root, @"UwvLlm.Shared.Public\Dtos"),
    Shared_StateDtosNamespace: "UwvLlm.Shared.Public.Dtos",
    Shared_StateDtoName: "State",
    Shared_CrudInterfacesDirectory: EnvironmentPathHelper.GetDirectory(root, @"UwvLlm.Shared.Public\CrudInterfaces"),
    Shared_CrudInterfacesNamespace: "UwvLlm.Shared.Public.CrudInterfaces",
    Shared_CrudInterfacesEnd: "CrudService",

    Core_CrudUseCasesDirectory: EnvironmentPathHelper.GetDirectory(root, @"UwvLlm.Infrastructure.Data\UseCases"),
    Core_CrudUseCasesNamespace: "UwvLlm.Infrastructure.Data.UseCases",
    Core_CrudUseCasesEnd: "UseCase",
    Core_CrudMappingsDirectory: EnvironmentPathHelper.GetDirectory(root, @"UwvLlm.Infrastructure.Data\Mappings"),
    Core_CrudMappingsNamespace: "UwvLlm.Infrastructure.Data.Mappings",
    Core_CrudMappingsEnd: "Mapping",
    Core_CrudServicesDirectory: EnvironmentPathHelper.GetDirectory(root, @"UwvLlm.Infrastructure.Data\CrudServices"),
    Core_CrudServicesNamespace: "UwvLlm.Infrastructure.Data.CrudServices",
    Core_CrudServicesEnd: "CrudService",
    Core_StateMappingDirectory: EnvironmentPathHelper.GetDirectory(root, @"UwvLlm.Infrastructure.Data\Mappings"),
    Core_StateMappingNamespace: "UwvLlm.Infrastructure.Data.Mappings",
    Core_StateMappingBegin: "State",
    Core_StateMappingEnd: "",
    Core_StateMappingName: "StateMapping",

    Extensions_Directory: EnvironmentPathHelper.GetDirectory(root, @"UwvLlm.Infrastructure.Data\Extensions"),
    Extensions_Namespace: "UwvLlm.Infrastructure.Data.Extensions",
    OverwriteServices: true,
    OverwriteServiceInterfaces: true,
    OverwriteMappers: true,
    OverwriteStateMapping: false,
    OverwriteUseCases: false
    );

var generator = new gAPI.CodeGen.Backend.BackendGenerator(config);
generator.Run();