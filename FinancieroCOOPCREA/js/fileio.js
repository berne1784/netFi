/**
 *@file 			ck1.seo@samsung.com
 *@brief 		File Input/Output Common Module
 *@author 		Seo Chang-kyo
 *@date 		8 October 2008
 */

var FileIO = {
	root : "WidgetMgr"
}

/**
 * @brief           Delete file
 * @remarks      Delete file
 * @param			Filename(String)
 */
FileIO.deleteFile = function(strFilename) {
    TRACE("FileIO.deleteFile("+strFilename+")");
    if (WMGlobal.FilePlugin.IsExistedPath("/mtd_down/common/"+this.root + "/" + strFilename) == 1) {
        TRACE(WMGlobal.FilePlugin.Delete("/mtd_down/common/"+this.root + "/" + strFilename));
    }
    TRACE("FileIO.deleteFile() End");
}

/**
 * @brief           Read all file
 * @remarks      Read all file
 * @param			Filename(String)
 * @return			Filecontents(String)
 */
FileIO.readAll = function (strFilename) {
    alert(strFilename);
	try {
		alert("FileIO.readAll(" + strFilename + ")");
		var fs = new FileSystem();
		if (fs.isValidCommonPath(this.root) == 0) {
			fs.createCommonDir(this.root);
		}
		fp = fs.openCommonFile(this.root + "/" + strFilename, "r");
		
		var fileContents = null;
		
		if (fp) { 
			fileContents = fp.readAll();
			fs.closeFile(fp);
		} else {
		    alert("File open failed");
		}
		
		return fileContents;
		alert("FileIO.readAll(" + strFilename + ") End");
	} catch (e) {
	    alert(e);
	}
}

/**
 * @brief            Read file line by line and return array
 * @remarks       File에서 줄단위로 데이터를 읽어 Array로 반환
 * @param			filename		Filename for read
 */
FileIO.readLine = function(strFilename) {
	try {
		TRACE("FileIO.readLine("+strFilename+")");
		var fs = new FileSystem();
		var tmpReturnContents= new Array();
		if (fs.isValidCommonPath(this.root) == 0) {
			fs.createCommonDir(this.root);
		}
		var fp = fs.openCommonFile(this.root + "/" + strFilename, "r");
		if(fp) {
            var strLine, strArr;
            while((strLine=fp.readLine())) {
            	tmpReturnContents.push(strLine);
            }
    		fs.closeFile(fp);
        } 
		return tmpReturnContents;
		TRACE("FileIO.readLine("+strFilename+") End");
	} catch (e) {
		TRACE(e);
	}
}

/**
 * @brief           Save file line by line
 * @remarks      내용을 받아 File에 저장
 * @param			filename		Filename for read
 */
FileIO.saveAll = function(strFilename, strContents) {
	try {
		TRACE("FileIO.saveAll("+strFilename+")");
		var fs = new FileSystem();
		if (fs.isValidCommonPath(this.root) == 0) {
			fs.createCommonDir(this.root);
		}
		var fp = fs.openCommonFile(this.root + "/" + strFilename, "w");
		if(fp) {
			fp.writeAll(strContents);
    		fs.closeFile(fp);
        } 
		TRACE("FileIO.saveAll("+strFilename+") End");
	} catch (e) {
		TRACE(e);
	}
}