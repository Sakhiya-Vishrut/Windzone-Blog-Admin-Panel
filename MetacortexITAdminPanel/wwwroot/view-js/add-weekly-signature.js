function setMinValue(startId,endId) {
    let startDate = document.getElementById(startId);
    let endDate = document.getElementById(endId);
    console.log(endDate);
    endDate.min = startDate.value;
}