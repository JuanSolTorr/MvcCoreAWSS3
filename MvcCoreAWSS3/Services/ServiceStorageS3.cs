using Amazon.S3;
using Amazon.S3.Model;
using System.Net;

namespace MvcCoreAWSS3.Services
{
    public class ServiceStorageS3
    {
        private string BucketName;

        private IAmazonS3 clientS3;

        public ServiceStorageS3(IConfiguration configuration, IAmazonS3 clientS3)
        {
            this.clientS3 = clientS3;
            this.BucketName = configuration.GetValue<string>("AWS:BucketName");
        }

        // Método para subir ficheros
        public async Task<int> UploadFileAsync(string fileName, Stream stream)
        {
            PutObjectRequest request = new PutObjectRequest
            {
                Key = fileName,
                BucketName = this.BucketName,
                InputStream = stream
            };

            PutObjectResponse response = await this.clientS3.PutObjectAsync(request);
            if (response.HttpStatusCode == HttpStatusCode.OK)
            {
                // Aquí haríamos lo que fuera...
            }

            int code = (int)response.HttpStatusCode;
            return code;
        }

        public async Task DeleteFileAsync(string fileName)
        {
            DeleteObjectResponse response = await this.clientS3.DeleteObjectAsync(this.BucketName, fileName);
        }

        // Método para recuperar todos los ficheros
        // debemos indicar la versión aunque no tengamos
        public async Task<List<string>> GetFilesAsync()
        {
            ListVersionsResponse response = await this.clientS3.ListVersionsAsync(this.BucketName);
            // Extraemos las keys (fileName), por defecto nos
            // devuelve la última versión
            if(response.Versions == null)
            {
                return null;
            }
            else
            {
                List<string> ficheros = response.Versions.Select(x => x.Key).ToList();
                return ficheros;
            }
        }

        public async Task<Stream> GetPrivateFileAsync(string fileName)
        {
            GetObjectResponse response = await this.clientS3.GetObjectAsync(this.BucketName, fileName);
            return response.ResponseStream;
        }
    }
}
