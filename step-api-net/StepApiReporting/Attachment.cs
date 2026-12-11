using System;

namespace Step.Grid.IO
{
    [Serializable]
    public class Attachment
    {
        public string name;

        public string mimeType;

        public string description;

        public string hexContent;

        public Boolean isDirectory;
    }

    public class AttachmentHelper
    {
        public static string Base64Encode(byte[] bytes)
        {
            return Convert.ToBase64String(bytes);
        }

        public static byte[] Base64Decode(string base64EncodedData)
        {
            return Convert.FromBase64String(base64EncodedData);
        }

        public static Attachment GenerateAttachmentForException(Exception e)
        {
            return GenerateAttachmentFromByteArray(System.Text.Encoding.UTF8.GetBytes(e.ToString()), "exception.log", "text/plain");
        }

        public static Attachment GenerateAttachmentFromByteArray(byte[] bytes, string attachmentName, string mimeType)
        {
            Attachment attachment = new Attachment
            {
                name = attachmentName,
                mimeType = mimeType,
                hexContent = Base64Encode(bytes)
            };
            return attachment;
        }

        public static Attachment GenerateAttachmentFromByteArray(byte[] bytes, string attachmentName)
        {
            // Attachment storage will try to auto-determine mimeType, or fall back to application/octet-stream
            return GenerateAttachmentFromByteArray(bytes, attachmentName, null);
        }
    }

}
