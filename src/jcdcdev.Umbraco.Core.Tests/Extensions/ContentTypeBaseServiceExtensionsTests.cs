using Moq;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services;
using jcdcdev.Umbraco.Core.Extensions;
using UmbracoConstants = Umbraco.Cms.Core.Constants;

namespace jcdcdev.Umbraco.Core.Tests.Extensions;

public class ContentTypeBaseServiceExtensionsTests
{
    private static EntityContainer Container(int id, int parentId, string name) =>
        new(id, Guid.NewGuid(), parentId, $"-1,{id}", 1, 0, UmbracoConstants.ObjectTypes.DocumentType, name, -1);

    private static IContentType ContentType(int parentId, Guid key)
    {
        var contentType = new Mock<IContentType>();
        contentType.Setup(x => x.ParentId).Returns(parentId);
        contentType.Setup(x => x.Key).Returns(key);
        return contentType.Object;
    }

    [Fact]
    public void GetAllContainers_Calls_GetContainers_With_Empty_Array()
    {
        var service = new Mock<IContentTypeBaseService<IContentType>>();
        var containers = new[] { Container(1, -1, "Folder") };
        service.Setup(x => x.GetContainers(It.IsAny<int[]>())).Returns(containers);

        var result = service.Object.GetAllContainers().ToArray();

        Assert.Equal(containers, result);
        service.Verify(x => x.GetContainers(It.Is<int[]>(ids => ids.Length == 0)), Times.Once());
    }

    [Fact]
    public void DeleteAllEmptyContainers_Deletes_Only_Empty_Containers()
    {
        var service = new Mock<IContentTypeBaseService<IContentType>>();
        service.Setup(x => x.GetAll()).Returns([ContentType(parentId: 1, key: Guid.NewGuid())]);
        service
            .Setup(x => x.GetContainers(It.IsAny<int[]>()))
            .Returns([Container(1, -1, "Used"), Container(2, -1, "Empty")]);

        service.Object.DeleteAllEmptyContainers();

        service.Verify(x => x.DeleteContainer(1, It.IsAny<int>()), Times.Never());
        service.Verify(x => x.DeleteContainer(2, It.IsAny<int>()), Times.Once());
    }

    [Fact]
    public void DeleteAllEmptyContainers_Deletes_All_Containers_When_No_Content_Types_Exist()
    {
        var service = new Mock<IContentTypeBaseService<IContentType>>();
        service.Setup(x => x.GetAll()).Returns([]);
        service
            .Setup(x => x.GetContainers(It.IsAny<int[]>()))
            .Returns([Container(1, -1, "One"), Container(2, -1, "Two")]);

        service.Object.DeleteAllEmptyContainers();

        service.Verify(x => x.DeleteContainer(1, It.IsAny<int>()), Times.Once());
        service.Verify(x => x.DeleteContainer(2, It.IsAny<int>()), Times.Once());
    }

    [Fact]
    public void GetOrCreateFolder_Returns_Existing_Container_Matching_Name_Case_Insensitively()
    {
        var service = new Mock<IContentTypeBaseService<IContentType>>();
        var existing = Container(5, -1, "MyFolder");
        service.Setup(x => x.GetContainers(It.IsAny<int[]>())).Returns([existing]);

        var result = service.Object.GetOrCreateFolder("myfolder");

        Assert.Same(existing, result);
        service.Verify(x => x.CreateContainer(It.IsAny<int>(), It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<int>()), Times.Never());
    }

    [Fact]
    public void GetOrCreateFolder_Ignores_Container_With_Different_Parent()
    {
        var service = new Mock<IContentTypeBaseService<IContentType>>();
        var sibling = Container(5, -1, "MyFolder");
        service.Setup(x => x.GetContainers(It.IsAny<int[]>())).Returns([sibling]);

        var created = new EntityContainer(6, Guid.NewGuid(), 10, "-1,10,6", 2, 0, UmbracoConstants.ObjectTypes.DocumentType, "MyFolder", -1);
        var operationResult = new OperationResult<OperationResultType, EntityContainer>(OperationResultType.Success, new EventMessages(), created);
        service
            .Setup(x => x.CreateContainer(10, It.IsAny<Guid>(), "MyFolder", It.IsAny<int>()))
            .Returns(Attempt<OperationResult<OperationResultType, EntityContainer>>.Succeed(operationResult));

        var result = service.Object.GetOrCreateFolder("MyFolder", 10);

        Assert.Same(created, result);
        service.Verify(x => x.CreateContainer(10, It.IsAny<Guid>(), "MyFolder", It.IsAny<int>()), Times.Once());
    }

    [Fact]
    public void GetOrCreateFolder_Creates_Folder_When_Missing()
    {
        var service = new Mock<IContentTypeBaseService<IContentType>>();
        service.Setup(x => x.GetContainers(It.IsAny<int[]>())).Returns([]);

        var created = new EntityContainer(7, Guid.NewGuid(), -1, "-1,7", 1, 0, UmbracoConstants.ObjectTypes.DocumentType, "NewFolder", -1);
        var operationResult = new OperationResult<OperationResultType, EntityContainer>(OperationResultType.Success, new EventMessages(), created);
        service
            .Setup(x => x.CreateContainer(-1, It.IsAny<Guid>(), "NewFolder", It.IsAny<int>()))
            .Returns(Attempt<OperationResult<OperationResultType, EntityContainer>>.Succeed(operationResult));

        var result = service.Object.GetOrCreateFolder("NewFolder");

        Assert.Same(created, result);
    }

    [Fact]
    public void GetOrCreateFolder_Throws_When_Container_Cannot_Be_Created()
    {
        var service = new Mock<IContentTypeBaseService<IContentType>>();
        service.Setup(x => x.GetContainers(It.IsAny<int[]>())).Returns([]);
        service
            .Setup(x => x.CreateContainer(It.IsAny<int>(), It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<int>()))
            .Returns(Attempt<OperationResult<OperationResultType, EntityContainer>>.Fail(
                new OperationResult<OperationResultType, EntityContainer>(OperationResultType.Failed, new EventMessages())));

        Assert.Throws<Exception>(() => service.Object.GetOrCreateFolder("Missing"));
    }
}
