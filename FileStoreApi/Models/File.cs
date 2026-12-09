using System;
using System.Collections.Generic;

namespace FileStoreApi.Models;

public partial class File
{
    public Guid Id { get; set; }

    public byte[]? FileDate { get; set; }

    public string? FileName { get; set; }

    public string? ContentType { get; set; }

    public DateTime? RegTime { get; set; }
}
