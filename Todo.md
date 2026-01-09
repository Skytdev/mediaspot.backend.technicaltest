# TODO

1. Asset refactoring audio/video
make Asset abstract, then AudioAsset and VideoAsset

2.Transcode
status transitions too loose - enforce Pending->Running->Succeeded/Failed only
add retry counter
job timeout for stuck ones

3.Archiving
needs external API calls (S3, Azure Blob)
steps: validate -> call API -> update status -> publish events
events: AssetArchiveStarted, AssetArchived, AssetArchiveFailed