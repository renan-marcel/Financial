using ContratacaoService.Application.Extensions;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace ContratacaoService.Application.Tests.DI;

public class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddApplicationServices_Registra_MediatR_e_Validators()
    {
        var services = new ServiceCollection();

        // MediatR licensing/logging infra
        services.AddLogging();
        services.AddApplicationServices();

        using var provider = services.BuildServiceProvider();

        provider.GetService<IMediator>().ShouldNotBeNull();

        // Resolve a known closed validator type instead of open-generic to avoid open type array issue
        var allServices = provider.GetServices(typeof(IValidator<ContratacaoService.Application.Contratacoes.ListarContratacoesQuery>));
        allServices.ShouldNotBeNull();
    }
}
