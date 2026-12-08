Changes to handle indexers:

* DONE - Expand `PropertyModel` to have `IsIndexer` property (indexers are properties after all, and that's what I do in Rocks)
* DONE - Create `IndexerAccessorBuilder` to build the extension code for indexers
* DONE - In `AccessorBuilder`'s constructor, when properties are being enumerated, switch to use either `PropertyAccessorBuilder` or `IndexerAccessorBuilder` based on `IsIndexer`
* DONE - Remove the indexer filter in `AccessorMapModel.Create()`, keep indexers in the list of property models
    * DONE - Check: What does `property.CanBeReferencedByName` return for indexers?
* Add tests
    * Unit
    * Integration