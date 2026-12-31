using Moq;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services;
using jcdcdev.Umbraco.Core.Extensions;
using UmbracoConstants = Umbraco.Cms.Core.Constants;
using EntityContainerOperationStatus = Umbraco.Cms.Core.Services.OperationStatus.EntityContainerOperationStatus;

namespace jcdcdev.Umbraco.Core.Tests.Extensions;

public class DataTypeContainerServiceExtensionsTests
{
    private static EntityContainer Container(int id, int parentId, string name) =>
        new(id, Guid.NewGuid(), parentId, $"-1,{id}", 1, 0, UmbracoConstants.ObjectTypes.DataType, name, -1);

    private static IDataType DataType(int parentId, Guid key)
    {
        var dataType = new Mock<IDataType>();
        dataType.Setup(x => x.ParentId).Returns(parentId);
        dataType.Setup(x => x.Key).Returns(key);
        return dataType.Object;
    }

    [Fact]
    public async Task DeleteAllEmptyContainersAsync_Deletes_Only_Empty_Containers()
    {
        var containerService = new Mock<IDataTypeContainerService>();
        var dataTypeService = new Mock<IDataTypeService>();
        var used = Container(1, -1, "Used");
        var empty = Container(2, -1, "Empty");
        containerService
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync([used, empty]);
        dataTypeService
            .Setup(x => x.GetAllAsync(It.IsAny<Guid[]>()))
            .ReturnsAsync([DataType(parentId: 1, key: Guid.NewGuid())]);
        containerService
            .Setup(x => x.DeleteAsync(It.IsAny<Guid>(), It.IsAny<Guid>()))
            .ReturnsAsync(Attempt<EntityContainer, EntityContainerOperationStatus>.Succeed(EntityContainerOperationStatus.Success));

        await containerService.Object.DeleteAllEmptyContainersAsync(dataTypeService.Object);

        containerService.Verify(x => x.DeleteAsync(used.Key, UmbracoConstants.Security.SuperUserKey), Times.Never());
        containerService.Verify(x => x.DeleteAsync(empty.Key, UmbracoConstants.Security.SuperUserKey), Times.Once());
    }

    [Fact]
    public async Task DeleteAllEmptyContainersAsync_Uses_Provided_User_Key()
    {
        var containerService = new Mock<IDataTypeContainerService>();
        var dataTypeService = new Mock<IDataTypeService>();
        var empty = Container(2, -1, "Empty");
        containerService.Setup(x => x.GetAllAsync()).ReturnsAsync([empty]);
        dataTypeService.Setup(x => x.GetAllAsync(It.IsAny<Guid[]>())).ReturnsAsync([]);
        var userKey = Guid.NewGuid();
        containerService
            .Setup(x => x.DeleteAsync(It.IsAny<Guid>(), It.IsAny<Guid>()))
            .ReturnsAsync(Attempt<EntityContainer, EntityContainerOperationStatus>.Succeed(EntityContainerOperationStatus.Success));

        await containerService.Object.DeleteAllEmptyContainersAsync(dataTypeService.Object, userKey);

        containerService.Verify(x => x.DeleteAsync(empty.Key, userKey), Times.Once());
    }

    [Fact]
    public async Task GetOrCreateFolderAsync_Returns_Existing_Folder_Case_Insensitively()
    {
        var containerService = new Mock<IDataTypeContainerService>();
        var existing = Container(3, -1, "MyFolder");
        containerService.Setup(x => x.GetAllAsync()).ReturnsAsync([existing]);

        var result = await containerService.Object.GetOrCreateFolderAsync("myfolder");

        Assert.Same(existing, result);
        containerService.Verify(
            x => x.CreateAsync(It.IsAny<Guid?>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<Guid>()),
            Times.Never());
    }

    [Fact]
    public async Task GetOrCreateFolderAsync_Creates_Folder_With_Default_Keys()
    {
        var containerService = new Mock<IDataTypeContainerService>();
        containerService.Setup(x => x.GetAllAsync()).ReturnsAsync([]);
        var created = Container(4, -1, "NewFolder");
        containerService
            .Setup(x => x.CreateAsync(null, "NewFolder", UmbracoConstants.System.RootKey, UmbracoConstants.Security.SuperUserKey))
            .ReturnsAsync(Attempt<EntityContainer, EntityContainerOperationStatus>.Succeed(
                EntityContainerOperationStatus.Success,
                created));

        var result = await containerService.Object.GetOrCreateFolderAsync("NewFolder");

        Assert.Same(created, result);
    }

    [Fact]
    public async Task GetOrCreateFolderAsync_Creates_Folder_With_Custom_Keys_And_Parent()
    {
        var containerService = new Mock<IDataTypeContainerService>();
        containerService.Setup(x => x.GetAllAsync()).ReturnsAsync([]);
        var parentKey = Guid.NewGuid();
        var userKey = Guid.NewGuid();
        var created = Container(5, 10, "Child");
        containerService
            .Setup(x => x.CreateAsync(null, "Child", parentKey, userKey))
            .ReturnsAsync(Attempt<EntityContainer, EntityContainerOperationStatus>.Succeed(
                EntityContainerOperationStatus.Success,
                created));

        var result = await containerService.Object.GetOrCreateFolderAsync("Child", 10, parentKey, userKey);

        Assert.Same(created, result);
    }

    [Fact]
    public async Task GetOrCreateFolderAsync_Throws_When_Create_Fails()
    {
        var containerService = new Mock<IDataTypeContainerService>();
        containerService.Setup(x => x.GetAllAsync()).ReturnsAsync([]);
        var exception = new InvalidOperationException("boom");
        containerService
            .Setup(x => x.CreateAsync(It.IsAny<Guid?>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<Guid>()))
            .ReturnsAsync(Attempt<EntityContainer, EntityContainerOperationStatus>.Fail(
                EntityContainerOperationStatus.NotFound,
                exception));

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            containerService.Object.GetOrCreateFolderAsync("Broken"));

        Assert.Contains("Broken", thrown.Message);
        Assert.Same(exception, thrown.InnerException);
    }
}
