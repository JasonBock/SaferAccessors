Changes to handle indexers:

* DONE - Expand `PropertyModel` to have `IsIndexer` property (indexers are properties after all, and that's what I do in Rocks)
* Create `IndexerAccessorBuilder` to build the extension code for indexers
* In `AccessorBuilder`'s constructor, when properties are being enumerated, switch to use either `PropertyAccessorBuilder` or `IndexerAccessorBuilder` based on `IsIndexer`
* Remove the indexer filter in `AccessorMapModel.Create()`, keep indexers in the list of property models
* Add tests
    * Unit
    * Integration