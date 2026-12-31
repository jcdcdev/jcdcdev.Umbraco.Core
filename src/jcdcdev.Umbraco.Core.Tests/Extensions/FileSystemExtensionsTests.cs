using Moq;
using Umbraco.Cms.Core.IO;
using jcdcdev.Umbraco.Core.Extensions;

namespace jcdcdev.Umbraco.Core.Tests.Extensions;

public class FileSystemExtensionsTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void GetFiles_Returns_Empty_For_Blank_Path(string? path)
    {
        var fs = new Mock<IFileSystem>();
        fs.Setup(x => x.GetRelativePath(It.IsAny<string>())).Returns((string p) => p);

        var result = FileSystemExtensions.GetFiles(fs.Object, path);

        Assert.Empty(result);
        fs.Verify(x => x.DirectoryExists(It.IsAny<string>()), Times.Never());
    }

    [Fact]
    public void GetFiles_Returns_Empty_When_Directory_Does_Not_Exist()
    {
        var fs = new Mock<IFileSystem>();
        fs.Setup(x => x.GetRelativePath(It.IsAny<string>())).Returns((string p) => p);
        fs.Setup(x => x.DirectoryExists("/missing")).Returns(false);

        var result = FileSystemExtensions.GetFiles(fs.Object, "/missing");

        Assert.Empty(result);
        fs.Verify(x => x.GetFiles(It.IsAny<string>()), Times.Never());
    }

    [Fact]
    public void GetFiles_Returns_Non_Recursive_Files_Only()
    {
        var fs = new Mock<IFileSystem>();
        fs.Setup(x => x.GetRelativePath(It.IsAny<string>())).Returns((string p) => p);
        fs.Setup(x => x.DirectoryExists("/root")).Returns(true);
        fs.Setup(x => x.GetFiles("/root")).Returns(["/root/a.txt", "/root/b.txt"]);

        var result = FileSystemExtensions.GetFiles(fs.Object, "/root").ToArray();

        Assert.Equal(["/root/a.txt", "/root/b.txt"], result);
        fs.Verify(x => x.GetDirectories(It.IsAny<string>()), Times.Never());
    }

    [Fact]
    public void GetFiles_Returns_Recursive_Files()
    {
        var fs = new Mock<IFileSystem>();
        fs.Setup(x => x.GetRelativePath(It.IsAny<string>())).Returns((string p) => p);
        fs.Setup(x => x.DirectoryExists(It.IsAny<string>())).Returns(true);
        fs.Setup(x => x.GetFiles("/root")).Returns(["/root/a.txt"]);
        fs.Setup(x => x.GetDirectories("/root")).Returns(["/root/one"]);
        fs.Setup(x => x.GetFiles("/root/one")).Returns(["/root/one/b.txt"]);
        fs.Setup(x => x.GetDirectories("/root/one")).Returns(["/root/one/nested"]);
        fs.Setup(x => x.GetFiles("/root/one/nested")).Returns(["/root/one/nested/c.txt"]);
        fs.Setup(x => x.GetDirectories("/root/one/nested")).Returns([]);

        var result = FileSystemExtensions.GetFiles(fs.Object, "/root", true).ToArray();

        Assert.Equal(["/root/a.txt", "/root/one/b.txt", "/root/one/nested/c.txt"], result);
    }

    [Fact]
    public void CreateDirectoryIfNotExists_Does_Nothing_When_Cannot_Add_Physical()
    {
        var fs = new Mock<IFileSystem>();
        fs.Setup(x => x.GetRelativePath(It.IsAny<string>())).Returns((string p) => p);
        fs.Setup(x => x.CanAddPhysical).Returns(false);

        fs.Object.CreateDirectoryIfNotExists("/new");

        fs.Verify(x => x.DirectoryExists(It.IsAny<string>()), Times.Never());
        VerifyFolderCreated(fs, "/new", Times.Never());
    }

    [Fact]
    public void CreateDirectoryIfNotExists_Creates_Missing_Folder()
    {
        var fs = new Mock<IFileSystem>();
        fs.Setup(x => x.GetRelativePath(It.IsAny<string>())).Returns((string p) => p);
        fs.Setup(x => x.CanAddPhysical).Returns(true);
        fs.Setup(x => x.DirectoryExists("/new")).Returns(false);

        fs.Object.CreateDirectoryIfNotExists("/new");

        VerifyFolderCreated(fs, "/new", Times.Once());
    }

    [Fact]
    public void CreateDirectoryIfNotExists_Does_Not_Create_Existing_Folder()
    {
        var fs = new Mock<IFileSystem>();
        fs.Setup(x => x.GetRelativePath(It.IsAny<string>())).Returns((string p) => p);
        fs.Setup(x => x.CanAddPhysical).Returns(true);
        fs.Setup(x => x.DirectoryExists("/existing")).Returns(true);

        fs.Object.CreateDirectoryIfNotExists("/existing");

        VerifyFolderCreated(fs, "/existing", Times.Never());
    }

    [Fact]
    public void DeleteDirectoryIfExists_Deletes_Existing_Directory()
    {
        var fs = new Mock<IFileSystem>();
        fs.Setup(x => x.GetRelativePath(It.IsAny<string>())).Returns((string p) => p);
        fs.Setup(x => x.DirectoryExists("/temp")).Returns(true);

        fs.Object.DeleteDirectoryIfExists("/temp", true);

        fs.Verify(x => x.DeleteDirectory("/temp", true), Times.Once());
    }

    [Fact]
    public void DeleteDirectoryIfExists_Does_Nothing_When_Directory_Is_Missing()
    {
        var fs = new Mock<IFileSystem>();
        fs.Setup(x => x.GetRelativePath(It.IsAny<string>())).Returns((string p) => p);
        fs.Setup(x => x.DirectoryExists("/temp")).Returns(false);

        fs.Object.DeleteDirectoryIfExists("/temp", true);

        fs.Verify(x => x.DeleteDirectory(It.IsAny<string>(), It.IsAny<bool>()), Times.Never());
    }

    [Fact]
    public void CreateOrEmptyIfExists_Does_Nothing_When_Cannot_Add_Physical()
    {
        var fs = new Mock<IFileSystem>();
        fs.Setup(x => x.GetRelativePath(It.IsAny<string>())).Returns((string p) => p);
        fs.Setup(x => x.CanAddPhysical).Returns(false);

        fs.Object.CreateOrEmptyIfExists("/backup");

        fs.Verify(x => x.DeleteDirectory(It.IsAny<string>(), It.IsAny<bool>()), Times.Never());
        VerifyFolderCreated(fs, "/backup", Times.Never());
    }

    [Fact]
    public void CreateOrEmptyIfExists_Deletes_Existing_Directory_Then_Creates_It()
    {
        var fs = new Mock<IFileSystem>();
        fs.Setup(x => x.GetRelativePath(It.IsAny<string>())).Returns((string p) => p);
        fs.Setup(x => x.CanAddPhysical).Returns(true);
        fs.Setup(x => x.DirectoryExists("/backup")).Returns(true);

        fs.Object.CreateOrEmptyIfExists("/backup");

        fs.Verify(x => x.DeleteDirectory("/backup", true), Times.Once());
        VerifyFolderCreated(fs, "/backup", Times.Once());
    }

    [Fact]
    public void CreateOrEmptyIfExists_Creates_Missing_Directory()
    {
        var fs = new Mock<IFileSystem>();
        fs.Setup(x => x.GetRelativePath(It.IsAny<string>())).Returns((string p) => p);
        fs.Setup(x => x.CanAddPhysical).Returns(true);
        fs.Setup(x => x.DirectoryExists("/backup")).Returns(false);

        fs.Object.CreateOrEmptyIfExists("/backup");

        fs.Verify(x => x.DeleteDirectory(It.IsAny<string>(), It.IsAny<bool>()), Times.Never());
        VerifyFolderCreated(fs, "/backup", Times.Once());
    }

    private static void VerifyFolderCreated(Mock<IFileSystem> fs, string path, Times times)
    {
        fs.Verify(x => x.AddFile(
            It.Is<string>(p => p.StartsWith($"{path}/") && p.EndsWith(".tmp")),
            It.IsAny<Stream>()), times);
        fs.Verify(x => x.DeleteFile(
            It.Is<string>(p => p.StartsWith($"{path}/") && p.EndsWith(".tmp"))), times);
    }
}
