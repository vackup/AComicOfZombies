using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content.Pipeline;
using Microsoft.Xna.Framework.Content.Pipeline.Audio;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Framework.Content.Pipeline.Builder;

var repositoryRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
var contentCollectionArgs = new ContentBuilderParams
{
    Mode = ContentBuilderMode.Builder,
    WorkingDirectory = repositoryRoot,
    SourceDirectory = Path.Combine("ACoZ", "Content"),
    OutputDirectory = Path.Combine("ACoZ", "bin", "Debug", "net10.0"),
    IntermediateDirectory = Path.Combine("ACoZ", "obj", "Debug", "net10.0", "Content"),
    Platform = TargetPlatform.DesktopGL,
    GraphicsProfile = GraphicsProfile.Reach,
    CompressContent = false
};
var builder = new Builder();

if (args is not null && args.Length > 0)
{
    builder.Run(args);
}
else
{
    builder.Run(contentCollectionArgs);
}

return builder.FailedToBuild > 0 ? -1 : 0;

public sealed class Builder : ContentBuilder
{
    public override IContentCollection GetContentCollection()
    {
        var content = new ContentCollection();

        content.Include<WildcardRule>("*.png", new TextureImporter(), new TextureProcessor
        {
            ColorKeyColor = Color.Magenta,
            ColorKeyEnabled = true,
            GenerateMipmaps = false,
            PremultiplyAlpha = true,
            ResizeToPowerOfTwo = false,
            MakeSquare = false,
            TextureFormat = TextureProcessorOutputFormat.Color
        });

        content.Include<WildcardRule>("**/*.png", new TextureImporter(), new TextureProcessor
        {
            ColorKeyColor = Color.Magenta,
            ColorKeyEnabled = true,
            GenerateMipmaps = false,
            PremultiplyAlpha = true,
            ResizeToPowerOfTwo = false,
            MakeSquare = false,
            TextureFormat = TextureProcessorOutputFormat.Color
        });

        content.Include<WildcardRule>("Fonts/*.spritefont", new FontDescriptionImporter(), new FontDescriptionProcessor
        {
            PremultiplyAlpha = true,
            TextureFormat = TextureProcessorOutputFormat.Compressed
        });

        content.Include<WildcardRule>("Sounds/*.mp3", new Mp3Importer(), new SoundEffectProcessor
        {
            Quality = ConversionQuality.Best
        });
        content.Include<WildcardRule>("Sounds/**/*.mp3", new Mp3Importer(), new SoundEffectProcessor
        {
            Quality = ConversionQuality.Best
        });
        content.Include<WildcardRule>("Sounds/**/*.wav", new WavImporter(), new SoundEffectProcessor
        {
            Quality = ConversionQuality.Best
        });
        content.Include("Sounds/Music.mp3", new Mp3Importer(), new SongProcessor
        {
            Quality = ConversionQuality.Best
        });

        return content;
    }
}