using Amazon.Rekognition;
using Amazon.Rekognition.Model;
using Emgu.CV;
using Emgu.CV.Structure;
using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV.Util;
using Emgu.CV.CvEnum;
using Controllers;
using Models;
using System.Linq;

namespace CheckInNhanVien
{
	public partial class Form1 : Form
	{
		// Khai báo đối tượng VideoCapture trong thư viện Emgu.CV đã cài đặt để lấy hình ảnh từ camera
		private VideoCapture _capture;
		// Khai báo đối tượng CascadeClassifier để phát hiện khuôn mặt
		private CascadeClassifier _faceCascade;

		NhanVienControllers _nv;
		CheckInControllers _ci;
		CheckOutControllers _co;
		public Form1()
		{
			InitializeComponent();
			InitializeCamera();
		}

		private void InitializeCamera()
		{
			_capture = new VideoCapture(0, VideoCapture.API.DShow); // Sử dụng DirectShow API
			//_capture.SetCaptureProperty(CapProp.FrameWidth, 1280); // Đặt độ rộng khung hình
			//_capture.SetCaptureProperty(CapProp.FrameHeight, 720); // Đặt độ cao khung hình
			_capture.ImageGrabbed += ProcessFrame; // Gắn sự kiện ImageGrabbed để xử lý khung hình khi camera bắt được hình ảnh
			_faceCascade = new CascadeClassifier("Resource/haarcascade_frontalface_default.xml"); // Tải CascadeClassifier với file XML chứa dữ liệu nhận diện khuôn mặt
			_capture.Start(); // Bắt đầu lấy hình ảnh từ camera
		}

		private void ProcessFrame(object sender, EventArgs e)
		{
			Mat frame = new Mat(); // Tạo đối tượng Mat để lưu trữ khung hình từ camera
			_capture.Retrieve(frame); // Lấy khung hình hiện tại từ camera

			// Lật khung hình theo chiều ngang
			CvInvoke.Flip(frame, frame, FlipType.Horizontal);

			var image = frame.ToImage<Bgr, byte>(); // Chuyển đổi khung hình sang đối tượng Image của Emgu.CV
			var grayImage = image.Convert<Gray, byte>(); // Chuyển đổi khung hình sang ảnh xám để xử lý nhận diện khuôn mặt

			// Phát hiện các khuôn mặt trong ảnh xám
			var faces = _faceCascade.DetectMultiScale(grayImage, 1.1, 10, Size.Empty);
			foreach (var face in faces)
			{
				// Vẽ hình chữ nhật xung quanh mỗi khuôn mặt được phát hiện
				image.Draw(face, new Bgr(Color.Red), 3);
				// Lưu ảnh chứa khuôn mặt vào file tạm thời
				//string tempImagePath = Path.Combine(Path.GetTempPath(), $"capturedImage_{DateTime.Now:yyyyMMddHHmmssfff}.jpg");
				//image.ToBitmap().Save(tempImagePath); // Lưu hình ảnh dưới dạng Bitmap vào file tạm thời

				// Gọi hàm so sánh khuôn mặt với Collection
				//CompareFaceWithCollection(tempImagePath, "FaceData");
			}

			// Hiển thị hình ảnh có chứa khung nhận diện khuôn mặt lên PictureBox
			picCam.Image = image.ToBitmap(); // Chuyển hình ảnh vừa chụp sang Bitmap
		}

		//private async void CompareFaceWithCollection(string imagePath, string collectionId)
		//{

		//	try
		//	{
		//		// Khởi tạo đối tượng Amazon Rekognition Client để gọi API của AWS Rekognition
		//		using var rekognitionClient = new AmazonRekognitionClient();

		//		// Đọc dữ liệu ảnh từ đường dẫn tệp ảnh
		//		var imageBytes = File.ReadAllBytes(imagePath);

		//		// Tạo yêu cầu SearchFacesByImageRequest để tìm kiếm khuôn mặt trong Collection
		//		var searchFacesByImageRequest = new SearchFacesByImageRequest
		//		{
		//			CollectionId = collectionId, // ID của Collection
		//			Image = new Amazon.Rekognition.Model.Image
		//			{
		//				Bytes = new MemoryStream(imageBytes) // Dữ liệu ảnh
		//			},
		//			MaxFaces = 1, // Chỉ trả về tối đa một khuôn mặt
		//			FaceMatchThreshold = 70 // Ngưỡng độ tin cậy để xem xét khuôn mặt là khớp (có thể điều chỉnh)
		//		};

		//		// Gửi yêu cầu SearchFacesByImageRequest đến AWS Rekognition và nhận phản hồi
		//		var searchFacesByImageResponse = await rekognitionClient.SearchFacesByImageAsync(searchFacesByImageRequest);

		//		// Duyệt qua các khuôn mặt được tìm thấy
		//		foreach (var faceMatch in searchFacesByImageResponse.FaceMatches)
		//		{
		//			var face = faceMatch.Face; // Lấy thông tin khuôn mặt

		//			// Lấy externalImageId từ tên tệp hình ảnh
		//			string externalImageId = Path.GetFileNameWithoutExtension(imagePath);

		//			// So sánh ExternalImageId của khuôn mặt trong Collection với externalImageId được sinh ra từ tên tệp
		//			if (face.ExternalImageId == externalImageId)
		//			{
		//				// Trả về kết quả nếu tìm thấy khuôn mặt khớp
		//				NHANVIEN a = _nv.getItem(int.Parse(externalImageId));
		//				CHECKIN ci = new CHECKIN();
		//				ci.Manv = a.Manv;
		//				ci.Ngay = DateTime.Now.Date;
		//				ci.Giovao = DateTime.Now.ToString("HH:mm:ss");
		//				_ci.Add(ci);
		//				//MessageBox.Show($"Match found: {face.ExternalImageId} with {face.Confidence}% confidence", "Match Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
		//				MessageBox.Show("Xin chào: " + a.Tennv + "\nBạn đã vào làm vào ngày: " + DateTime.Now.ToString("dd/MM/yyyy") + "\nLúc: " + ci.Giovao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
		//				return;
		//			}
		//		}

		//		// Trả về kết quả nếu không tìm thấy khuôn mặt khớp
		//		MessageBox.Show("No Match Found","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
		//	}
		//	//using var rekognitionClient = new AmazonRekognitionClient();
		//	//var imageBytes = File.ReadAllBytes(imagePath);

		//	//var searchFacesByImageRequest = new SearchFacesByImageRequest
		//	//{
		//	//	CollectionId = collectionId,
		//	//	Image = new Amazon.Rekognition.Model.Image
		//	//                {
		//	//		Bytes = new MemoryStream(imageBytes)
		//	//	},
		//	//	MaxFaces = 1,
		//	//	FaceMatchThreshold = 70F
		//	//};

		//	//var searchFacesByImageResponse = await rekognitionClient.SearchFacesByImageAsync(searchFacesByImageRequest);

		//	//foreach (var faceMatch in searchFacesByImageResponse.FaceMatches)
		//	//{
		//	//	lblResult.Text = $"Face ID: {faceMatch.Face.FaceId}" + $"Similarity: {faceMatch.Similarity}";

		//	//}

		//	catch (Exception ex)
		//	{
		//		throw new Exception("Error: " + ex.Message); // Hiển thị lỗi nếu có bất kỳ ngoại lệ nào xảy ra
		//	}
		//}

		private async void CompareFaceWithCollection(string imagePath, string collectionId)
		{
			try
			{
				// Khởi tạo đối tượng Amazon Rekognition Client để gọi API của AWS Rekognition
				using var rekognitionClient = new AmazonRekognitionClient();

				// Đọc dữ liệu ảnh từ đường dẫn tệp ảnh
				var imageBytes = File.ReadAllBytes(imagePath);

				// Tạo yêu cầu SearchFacesByImageRequest để tìm kiếm khuôn mặt trong Collection
				var searchFacesByImageRequest = new SearchFacesByImageRequest
				{
					CollectionId = collectionId, // ID của Collection
					Image = new Amazon.Rekognition.Model.Image
					{
						Bytes = new MemoryStream(imageBytes) // Dữ liệu ảnh
					},
					MaxFaces = 1, // Chỉ trả về tối đa một khuôn mặt
					FaceMatchThreshold = 70 // Ngưỡng độ tin cậy để xem xét khuôn mặt là khớp (có thể điều chỉnh)
				};

				// Gửi yêu cầu SearchFacesByImageRequest đến AWS Rekognition và nhận phản hồi
				var searchFacesByImageResponse = await rekognitionClient.SearchFacesByImageAsync(searchFacesByImageRequest);

				// Kiểm tra nếu tìm thấy khuôn mặt khớp
				if (searchFacesByImageResponse.FaceMatches.Any())
				{
					var faceMatch = searchFacesByImageResponse.FaceMatches.First(); // Lấy khuôn mặt đầu tiên trong danh sách khớp
					var face = faceMatch.Face; // Lấy thông tin khuôn mặt

					// Trả về ExternalImageId của khuôn mặt khớp
					string externalImageId = face.ExternalImageId;

					// Tìm nhân viên với ExternalImageId
					NHANVIEN a = _nv.getItem(int.Parse(externalImageId));
					CHECKIN ci = new CHECKIN
					{
						Manv = a.Manv,
						Ngay = DateTime.Now.Date,
						Giovao = DateTime.Now.ToString("HH:mm:ss")
					};
					_ci.Add(ci);

					MessageBox.Show("Xin chào: " + a.Tennv + "\nBạn đã vào làm vào ngày: " + DateTime.Now.ToString("dd/MM/yyyy") + "\nLúc: " + ci.Giovao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				else
				{
					// Trả về kết quả nếu không tìm thấy khuôn mặt khớp
					MessageBox.Show("No Match Found", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
			}
			catch (Exception ex)
			{
				// Hiển thị lỗi nếu có bất kỳ ngoại lệ nào xảy ra
				MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private async void CompareFaceWithCollectionOut(string imagePath, string collectionId)
		{
			try
			{
				// Khởi tạo đối tượng Amazon Rekognition Client để gọi API của AWS Rekognition
				using var rekognitionClient = new AmazonRekognitionClient();

				// Đọc dữ liệu ảnh từ đường dẫn tệp ảnh
				var imageBytes = File.ReadAllBytes(imagePath);

				// Tạo yêu cầu SearchFacesByImageRequest để tìm kiếm khuôn mặt trong Collection
				var searchFacesByImageRequest = new SearchFacesByImageRequest
				{
					CollectionId = collectionId, // ID của Collection
					Image = new Amazon.Rekognition.Model.Image
					{
						Bytes = new MemoryStream(imageBytes) // Dữ liệu ảnh
					},
					MaxFaces = 1, // Chỉ trả về tối đa một khuôn mặt
					FaceMatchThreshold = 70 // Ngưỡng độ tin cậy để xem xét khuôn mặt là khớp (có thể điều chỉnh)
				};

				// Gửi yêu cầu SearchFacesByImageRequest đến AWS Rekognition và nhận phản hồi
				var searchFacesByImageResponse = await rekognitionClient.SearchFacesByImageAsync(searchFacesByImageRequest);

				// Kiểm tra nếu tìm thấy khuôn mặt khớp
				if (searchFacesByImageResponse.FaceMatches.Any())
				{
					var faceMatch = searchFacesByImageResponse.FaceMatches.First(); // Lấy khuôn mặt đầu tiên trong danh sách khớp
					var face = faceMatch.Face; // Lấy thông tin khuôn mặt

					// Trả về ExternalImageId của khuôn mặt khớp
					string externalImageId = face.ExternalImageId;

					// Tìm nhân viên với ExternalImageId
					NHANVIEN a = _nv.getItem(int.Parse(externalImageId));
					CHECKOUT co = new CHECKOUT();
					co.Manv = a.Manv;
					co.Ngay = DateTime.Now.Date;
					co.Giora = DateTime.Now.ToString("HH:mm:ss");
					_co.Add(co);
					//MessageBox.Show($"Match found: {face.ExternalImageId} with {face.Confidence}% confidence", "Match Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
					MessageBox.Show("Xin chào: " + a.Tennv + "\nBạn đã ra về vào ngày: " + DateTime.Now.ToString("dd/MM/yyyy") + "\nLúc: " + co.Giora, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					return;
				}
				else
				{
					// Trả về kết quả nếu không tìm thấy khuôn mặt khớp
					MessageBox.Show("No Match Found", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
			}
			catch (Exception ex)
			{
				// Hiển thị lỗi nếu có bất kỳ ngoại lệ nào xảy ra
				MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
		//private async void CompareFaceWithCollectionOut(string imagePath, string collectionId)
		//{

		//	try
		//	{
		//		// Khởi tạo đối tượng Amazon Rekognition Client để gọi API của AWS Rekognition
		//		using var rekognitionClient = new AmazonRekognitionClient();

		//		// Đọc dữ liệu ảnh từ đường dẫn tệp ảnh
		//		var imageBytes = File.ReadAllBytes(imagePath);

		//		// Tạo yêu cầu SearchFacesByImageRequest để tìm kiếm khuôn mặt trong Collection
		//		var searchFacesByImageRequest = new SearchFacesByImageRequest
		//		{
		//			CollectionId = collectionId, // ID của Collection
		//			Image = new Amazon.Rekognition.Model.Image
		//			{
		//				Bytes = new MemoryStream(imageBytes) // Dữ liệu ảnh
		//			},
		//			MaxFaces = 1, // Chỉ trả về tối đa một khuôn mặt
		//			FaceMatchThreshold = 70 // Ngưỡng độ tin cậy để xem xét khuôn mặt là khớp (có thể điều chỉnh)
		//		};

		//		// Gửi yêu cầu SearchFacesByImageRequest đến AWS Rekognition và nhận phản hồi
		//		var searchFacesByImageResponse = await rekognitionClient.SearchFacesByImageAsync(searchFacesByImageRequest);

		//		// Duyệt qua các khuôn mặt được tìm thấy
		//		foreach (var faceMatch in searchFacesByImageResponse.FaceMatches)
		//		{
		//			var face = faceMatch.Face; // Lấy thông tin khuôn mặt

		//			// Lấy externalImageId từ tên tệp hình ảnh
		//			string externalImageId = Path.GetFileNameWithoutExtension(imagePath);

		//			// So sánh ExternalImageId của khuôn mặt trong Collection với externalImageId được sinh ra từ tên tệp
		//			if (face.ExternalImageId == externalImageId)
		//			{
		//				// Trả về kết quả nếu tìm thấy khuôn mặt khớp
		//				NHANVIEN a = _nv.getItem(int.Parse(externalImageId));
		//				CHECKOUT co = new CHECKOUT();
		//				co.Manv = a.Manv;
		//				co.Ngay = DateTime.Now.Date;
		//				co.Giora = DateTime.Now.ToString("HH:mm:ss");
		//				_co.Add(co);
		//				//MessageBox.Show($"Match found: {face.ExternalImageId} with {face.Confidence}% confidence", "Match Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
		//				MessageBox.Show("Xin chào: " + a.Tennv + "\nBạn đã ra về vào ngày: " + DateTime.Now.ToString("dd/MM/yyyy") + "\nLúc: " + co.Giora, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
		//				return;
		//			}
		//		}

		//		// Trả về kết quả nếu không tìm thấy khuôn mặt khớp
		//		MessageBox.Show("No Match Found", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
		//	}

		//	catch (Exception ex)
		//	{
		//		MessageBox.Show("No Match Found", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); // Hiển thị lỗi nếu có bất kỳ ngoại lệ nào xảy ra
		//	}
		//}

		private void Form1_Load(object sender, EventArgs e)
		{
			_nv = new NhanVienControllers();
			_ci = new CheckInControllers();
			_co = new CheckOutControllers();
			
		}

		private void btnCheckIn_Click(object sender, EventArgs e)
		{
			Mat frame = new Mat(); // Tạo đối tượng Mat để lưu trữ khung hình từ camera
			_capture.Retrieve(frame); // Lấy khung hình hiện tại từ camera
			var image = frame.ToImage<Bgr, byte>(); // Chuyển đổi khung hình sang đối tượng Image của Emgu.CV

			string collectionId = "FaceData"; // ID của Collection trong AWS Rekognition
			//string externalImageId = "1"; // ID tùy chỉnh để so sánh khuôn mặt
			
			//if(string.IsNullOrEmpty(txtManv.Text))
			//{
			//	MessageBox.Show("Vui lòng nhập mã nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
			//	return;
			//}
			//else
			//{
				string file =  "temp.jpg";
				// Lưu ảnh chụp từ camera vào file tạm thời
				string tempImagePath = Path.Combine(Path.GetTempPath(), file);
				image.ToBitmap().Save(tempImagePath); // Lưu hình ảnh dưới dạng Bitmap vào file tạm thời
				// Gọi AWS Rekognition để so sánh khuôn mặt
				CompareFaceWithCollection(tempImagePath, collectionId);
			//}
			

			
			//, externalImageId
		}

		private void lblResult_Click(object sender, EventArgs e)
		{

		}

		private void btnCheckOut_Click(object sender, EventArgs e)
		{
			Mat frame = new Mat(); // Tạo đối tượng Mat để lưu trữ khung hình từ camera
			_capture.Retrieve(frame); // Lấy khung hình hiện tại từ camera
			var image = frame.ToImage<Bgr, byte>(); // Chuyển đổi khung hình sang đối tượng Image của Emgu.CV

			string collectionId = "FaceData"; // ID của Collection trong AWS Rekognition
			string externalImageId = "1"; // ID tùy chỉnh để so sánh khuôn mặt

			
				string file = "temp.jpg";
				// Lưu ảnh chụp từ camera vào file tạm thời
				string tempImagePath = Path.Combine(Path.GetTempPath(), file);
				image.ToBitmap().Save(tempImagePath); // Lưu hình ảnh dưới dạng Bitmap vào file tạm thời
													  // Gọi AWS Rekognition để so sánh khuôn mặt
				CompareFaceWithCollectionOut(tempImagePath, collectionId);
			
		}
	}
}
