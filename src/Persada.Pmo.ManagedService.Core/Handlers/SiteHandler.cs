using Microsoft.Extensions.Logging;
using AliasTopan.EitherPattern;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Repositories;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.Core.Models.Common;

namespace Persada.Pmo.ManagedService.Core.Handlers;

public sealed class SiteHandler
{
    private readonly ILogger<SiteHandler> _logger;
    private readonly Repository _repository;

    public SiteHandler(ILogger<SiteHandler> logger,
        Repository repository)
    {
        _logger = logger;
        _repository = repository;
    }

    public async Task<Either<IError, Success>> AddClusterAsync(Cluster cluster)
    {
        try
        {
            await _repository.AddClusterAsync(cluster);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> AddBulkClustersAsync(IEnumerable<Cluster> clusters)
    {
        try
        {
            await _repository.AddBulkClustersAsync(clusters);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, IReadOnlyList<Cluster>>> GetAllClusterAsync()
    {
        try
        {
            IReadOnlyList<Cluster> siteIds = await _repository.GetAllClusterAsync();
            return Either<IError, IReadOnlyList<Cluster>>.Success(siteIds);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<Cluster>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, PagedResult<Cluster>>> GetClusterAsync(
        ClusterFilter filter,
        int skip,
        int take)
    {
        try
        {
            PagedResult<Cluster> siteIds = await _repository.GetClusterAsync(
                filter: filter,
                offset: skip,
                limit: take
            );
            return Either<IError, PagedResult<Cluster>>.Success(siteIds);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, PagedResult<Cluster>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> AddSiteAsync(Site site)
    {
        try
        {
            await _repository.AddSiteAsync(site);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> AddBulkSitesAsync(IEnumerable<Site> sites)
    {
        try
        {
            await _repository.AddBulkSitesAsync(sites);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> UpsertSiteTeamAsync(SiteTeam siteTeam)
    {
        try
        {
            bool isSiteExist = await _repository.IsSiteExistAsync(siteTeam.SiteId);

            if (!isSiteExist)
            {
                NotFoundError notFound = new NotFoundError($"Site with id '{siteTeam.SiteId}' not found");
                return Either<IError, Success>.Error(notFound);
            }

            bool hasSiteTeam = await _repository.IsSiteTeamExistAsync(siteTeam.SiteId);

            if (hasSiteTeam)
                await _repository.UpdateSiteTeamAsync(siteTeam);
            else
                await _repository.AddSiteTeamAsync(siteTeam);

            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> AddSiteTeamAsync(SiteTeam siteTeam)
    {
        try
        {
            await _repository.AddSiteTeamAsync(siteTeam);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> UpdateSiteAsync(Site site)
    {
        try
        {
            await _repository.UpdateSiteAsync(site);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> UpdateSiteTeamAsync(SiteTeam siteTeam)
    {
        try
        {
            await _repository.UpdateSiteTeamAsync(siteTeam);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> AddBulkSiteTeamAsync(IEnumerable<SiteTeam> siteTeam)
    {
        try
        {
            await _repository.AddBulkSiteInfoAsync(siteTeam);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    //
    public async Task<Either<IError, IReadOnlyList<SiteSnippetDto>>> GetSiteSnippetsAsync()
    {
        try
        {
            IReadOnlyList<SiteSnippetDto> siteIds = await _repository.GetSiteSnippetsAsync();
            return Either<IError, IReadOnlyList<SiteSnippetDto>>.Success(siteIds);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<SiteSnippetDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, SiteDetailDto>> GetSiteDetailAsync(SiteFilter filter)
    {
        try
        {
            SiteDetailDto? site = await _repository.GetSiteDetailAsync(filter);

            if (site is not null)
                return Either<IError, SiteDetailDto>.Success(site);
            else
                return Either<IError, SiteDetailDto>.Error(new InternalServerError("404"));
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, SiteDetailDto>.Error(new InternalServerError(ex.Message));
        }
    }

    // // TODO: delete obsolete
    // [Obsolete]
    public async Task<Either<IError, IReadOnlyList<SiteDetailDto>>> GetAllSiteDetailsAsync()
    {
        try
        {
            IReadOnlyList<SiteDetailDto> sites = await _repository.GetAllSiteDetailsAsync();
            return Either<IError, IReadOnlyList<SiteDetailDto>>.Success(sites);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<SiteDetailDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, PagedResult<SiteDetailDto>>> GetSiteDetailsAsync(
        SiteFilter filter,
        int skip,
        int take)
    {
        try
        {
            PagedResult<SiteDetailDto> sites = await _repository.GetSiteDetailsAsync(
                filter: filter,
                offset: skip,
                limit: take);

            return Either<IError, PagedResult<SiteDetailDto>>.Success(sites);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, PagedResult<SiteDetailDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, IReadOnlyList<SiteMemberDto>>> GetSiteMembersAsync(SiteMemberFilter filter)
    {
        try
        {
            IReadOnlyList<SiteMemberDto> siteMembers = await _repository.GetSiteMembersAsync(filter);
            return Either<IError, IReadOnlyList<SiteMemberDto>>.Success(siteMembers);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<SiteMemberDto>>.Error(new InternalServerError(ex.Message));
        }
    }
}