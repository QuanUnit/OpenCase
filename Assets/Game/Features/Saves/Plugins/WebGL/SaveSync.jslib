mergeInto(LibraryManager.library, {
    SaveSync_Persist: function () {
        FS.syncfs(false, function (error) {
            if (error) {
                console.error("SaveSync_Persist failed", error);
            }
        });
    }
});
