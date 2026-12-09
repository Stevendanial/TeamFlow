using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamFlow.Domain.common;

namespace TeamFlow.Domain.Entities
{
    public class Attachment:BaseEntity
    {
        public string FileName { get; set; } = string.Empty;

        public string StoredFileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public string StoragePath { get; set; } = string.Empty;

        public Guid UploadedByUserId { get; set; }

        public Guid? TaskItemId { get; set; }

        public Guid? ProjectId { get; set; }
    }
}
