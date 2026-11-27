using System;
using System.Linq;
using System.Threading.Tasks;
using LinkDotNet.Blog.Domain;
using LinkDotNet.Blog.TestUtilities;
using LinkDotNet.Blog.Web.Features.AboutMe.Components;
using LinkDotNet.Blog.Web.Features.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TestContext = Xunit.TestContext;

namespace LinkDotNet.Blog.IntegrationTests.Web.Features.AboutMe.Components;

public sealed class ProfileEditTests : SqlDatabaseTestBase<ProfileInformationEntry>, IDisposable
{
    private readonly BunitContext ctx = new();

    public ProfileEditTests()
    {
        ctx.Services.AddScoped(_ => Repository);
        ctx.Services.AddScoped(_ => Substitute.For<ISortOrderCalculator>());
        ctx.JSInterop.SetupNativeDialog();
        ctx.JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public async Task ClickingEntryAndSavingUpdatesItInDatabase()
    {
        await Repository.StoreAsync(ProfileInformationEntry.Create("old content", 1000));
        var cut = RenderProfile(showAdminActions: true);

        await cut.WaitForElement(".profile-entry-editable").ClickAsync();
        cut.Find("#profile-entry-edit").Input("new content");
        await cut.Find("#profile-entry-save").ClickAsync();

        var entries = await DbContext.ProfileInformationEntries.AsNoTracking().ToListAsync(TestContext.Current.CancellationToken);
        entries.ShouldHaveSingleItem().Content.ShouldBe("new content");
        entries[0].SortOrder.ShouldBe(1000);
        cut.Find(".profile-keypoints li").TextContent.ShouldContain("new content");
        cut.FindAll("#profile-entry-edit").ShouldBeEmpty();
    }

    [Fact]
    public async Task PressingEnterSavesAndEscapeCancels()
    {
        await Repository.StoreAsync(ProfileInformationEntry.Create("first", 1000));
        await Repository.StoreAsync(ProfileInformationEntry.Create("second", 2000));
        var cut = RenderProfile(showAdminActions: true);

        await cut.WaitForElements(".profile-entry-editable")[0].ClickAsync();
        cut.Find("#profile-entry-edit").Input("first edited");
        await cut.Find("#profile-entry-edit").KeyDownAsync(new KeyboardEventArgs { Key = "Enter" });
        await cut.FindAll(".profile-entry-editable")[1].ClickAsync();
        cut.Find("#profile-entry-edit").Input("discarded");
        await cut.Find("#profile-entry-edit").KeyDownAsync(new KeyboardEventArgs { Key = "Escape" });

        var contents = (await DbContext.ProfileInformationEntries.AsNoTracking().OrderBy(e => e.SortOrder).ToListAsync(TestContext.Current.CancellationToken))
            .Select(e => e.Content);
        contents.ShouldBe(["first edited", "second"]);
        cut.FindAll(".profile-keypoints li")[1].TextContent.ShouldContain("second");
    }

    [Fact]
    public async Task BlankContentIsNotSaved()
    {
        await Repository.StoreAsync(ProfileInformationEntry.Create("content", 1000));
        var cut = RenderProfile(showAdminActions: true);

        await cut.WaitForElement(".profile-entry-editable").ClickAsync();
        cut.Find("#profile-entry-edit").Input(" ");
        await cut.Find("#profile-entry-save").ClickAsync();

        (await DbContext.ProfileInformationEntries.AsNoTracking().SingleAsync(TestContext.Current.CancellationToken)).Content.ShouldBe("content");
    }

    [Fact]
    public async Task EntriesAreNotEditableForVisitors()
    {
        await Repository.StoreAsync(ProfileInformationEntry.Create("content", 1000));

        var cut = RenderProfile(showAdminActions: false);

        cut.WaitForElement(".profile-keypoints li");
        cut.FindAll(".profile-entry-editable").ShouldBeEmpty();
    }

    private IRenderedComponent<Profile> RenderProfile(bool showAdminActions)
        => ctx.Render<Profile>(p => p
            .Add(s => s.ProfileInformation, new ProfileInformationBuilder().Build())
            .Add(s => s.ShowAdminActions, showAdminActions));

    public void Dispose() => ctx.Dispose();
}
