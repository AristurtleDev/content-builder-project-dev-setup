/// <summary>
/// Entry point for the Content Builder project, 
/// which when executed will build content according to the "Content Collection Strategy" defined in the Builder class.
/// </summary>
/// <remarks>
/// Make sure to validate the directory paths in the "ContentBuilderParams" for your specific project.
/// For more details regarding the Content Builder, see the MonoGame documentation: <tbc.>
/// </remarks>

using Microsoft.Xna.Framework.Content.Pipeline;
using MonoGame.Framework.Content.Pipeline.Builder;

var contentCollectionArgs = new ContentBuilderParams()
{
    Mode = ContentBuilderMode.Builder,
    WorkingDirectory = $"{AppContext.BaseDirectory}../../", // path to where your content folder can be located
    SourceDirectory = "Assets", // Not actually needed as this is the default, but added for reference
    Platform = TargetPlatform.DesktopGL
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

public class Builder : ContentBuilder
{
    public override IContentCollection GetContentCollection()
    {
        var contentCollection = new ContentCollection();

        // ------------------------------------------------------------------------------------------
        // Example that just imports all assets int he Assets directory
        // the default importer and processor will be applied kind of how
        // the MGCB editor automatically picked the importer and processor
        // when you first added an item to it
        // ------------------------------------------------------------------------------------------
        contentCollection.Include<WildcardRule>("*");

        // ------------------------------------------------------------------------------------------
        // I could have specified a specific asset type with extension
        // ------------------------------------------------------------------------------------------
        // contentCollection.Include<WildcardRule>("*.png");

    
        // ------------------------------------------------------------------------------------------
        // And if i wanted to specify the exact importer and processor to use
        // just add them as additional params
        // ------------------------------------------------------------------------------------------
        // contentCollection.Include<WildcardRule>("aristurtle.png", new TextureImporter(), new TextureProcessor() { PreMultiplyAlpha = true });

        // ------------------------------------------------------------------------------------------
        // There's also excludes
        // ------------------------------------------------------------------------------------------
        // contentCollection.Exclude<WildcardRule>("*.txt");

        // ------------------------------------------------------------------------------------------
        // Yours with the meshes might be something like this??????
        // ------------------------------------------------------------------------------------------
        // contentCollection.Include("Models/character.glb", new FbxImporter(),
        //     new MeshAnimatedModelProcessor()
        //     {
        //         Scale = 100.0f
        //     }
        // );
        

        return contentCollection;
    }
}