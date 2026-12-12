using AssetRipper.Primitives;
using AssetRipper.Processing;
using AssetRipper.SourceGenerated.Extensions;
using AssetRipper.SourceGenerated.Classes.ClassID_23;

namespace AssetRipper.Tests;

internal class StaticBatchedRendererTests
{
	[Test]
	public void RendererWithStaticBatchRangeIsBatched()
	{
		IMeshRenderer renderer = AssetCreator.CreateMeshRenderer(new UnityVersion(2022, 3, 22));
		Assert.That(renderer.Has_StaticBatchInfo_C25(), Is.True);
		renderer.StaticBatchInfo_C25!.FirstSubMesh = 4;
		renderer.StaticBatchInfo_C25!.SubMeshCount = 2;
		Assert.That(LightingDataProcessor.IsStaticallyBatched(renderer), Is.True);
	}

	[Test]
	public void PlainRendererIsNotBatched()
	{
		IMeshRenderer renderer = AssetCreator.CreateMeshRenderer(new UnityVersion(2022, 3, 22));
		Assert.That(LightingDataProcessor.IsStaticallyBatched(renderer), Is.False);
	}

	[Test]
	public void OldRendererWithSubsetIndicesIsBatched()
	{
		IMeshRenderer renderer = AssetCreator.CreateMeshRenderer(new UnityVersion(5, 0));
		Assert.That(renderer.Has_StaticBatchInfo_C25(), Is.False);
		Assert.That(renderer.Has_SubsetIndices_C25(), Is.True);
		Assert.That(LightingDataProcessor.IsStaticallyBatched(renderer), Is.False);
		renderer.SubsetIndices_C25!.Add(3);
		Assert.That(LightingDataProcessor.IsStaticallyBatched(renderer), Is.True);
	}
}
