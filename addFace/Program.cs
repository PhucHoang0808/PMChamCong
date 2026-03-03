using Amazon.Rekognition;
using Amazon.Rekognition.Model;
using System;
using System.IO;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

class Program
{
	static async Task Main(string[] args)
	{
		string collectionId = "FaceData";
		string imagePath = "HinhAnh/01d91b45766ed2308b7f.jpg";
		string externalImageId = "6";
		await AddFaceToCollection(collectionId, imagePath, externalImageId);
	}

	static async Task AddFaceToCollection(string collectionId, string imagePath, string externalImageId)
	{
		using var rekognitionClient = new AmazonRekognitionClient();
		var imageBytes = File.ReadAllBytes(imagePath);

		var indexFacesRequest = new IndexFacesRequest
		{
			CollectionId = collectionId,
			Image = new Amazon.Rekognition.Model.Image
			{
				Bytes = new MemoryStream(imageBytes)
			},
			DetectionAttributes = new List<string> { "ALL" },
			ExternalImageId = externalImageId,
			MaxFaces = 1,
			QualityFilter = QualityFilter.AUTO
		};

		var indexFacesResponse = await rekognitionClient.IndexFacesAsync(indexFacesRequest);

		foreach (var faceRecord in indexFacesResponse.FaceRecords)
		{
			Console.WriteLine($"Face ID: {faceRecord.Face.FaceId}");
			Console.WriteLine($"Location: {faceRecord.Face.BoundingBox}");
			Console.WriteLine($"External Image ID: {faceRecord.Face.ExternalImageId}");
		}
	}
}

//using Amazon.Rekognition;
//using Amazon.Rekognition.Model;
//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;


//class Program
//{
//	static async Task Main(string[] args)
//	{
//		string collectionId = "FaceData"; // Replace with your collection ID

//		try
//		{
//			await DeleteAllFacesFromCollection(collectionId);
//			Console.WriteLine("All faces have been deleted from the collection.");
//		}
//		catch (Exception ex)
//		{
//			Console.WriteLine($"Error deleting faces from collection: {ex.Message}");
//		}
//	}

//	static async Task DeleteAllFacesFromCollection(string collectionId)
//	{
//		using var rekognitionClient = new AmazonRekognitionClient();

//		List<string> faceIdsToDelete = new List<string>();

//		string paginationToken = null;
//		do
//		{
//			var listFacesRequest = new ListFacesRequest
//			{
//				CollectionId = collectionId,
//				MaxResults = 1000, // You can adjust the number based on your needs
//				NextToken = paginationToken
//			};

//			var listFacesResponse = await rekognitionClient.ListFacesAsync(listFacesRequest);
//			faceIdsToDelete.AddRange(listFacesResponse.Faces.ConvertAll(face => face.FaceId));
//			paginationToken = listFacesResponse.NextToken;
//		} while (paginationToken != null);

//		if (faceIdsToDelete.Count > 0)
//		{
//			var deleteFacesRequest = new DeleteFacesRequest
//			{
//				CollectionId = collectionId,
//				FaceIds = faceIdsToDelete
//			};

//			var deleteFacesResponse = await rekognitionClient.DeleteFacesAsync(deleteFacesRequest);

//			Console.WriteLine($"Deleted {deleteFacesResponse.DeletedFaces.Count} faces from collection {collectionId}.");
//		}
//		else
//		{
//			Console.WriteLine($"No faces found in collection {collectionId}.");
//		}
//	}
//}
