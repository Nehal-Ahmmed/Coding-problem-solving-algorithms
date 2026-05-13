function getRecipie(foodName, callback){ 
    setTimeout(() => {
        console.log("Searching the recipie from Database."); 
        
    }, 1000);

    setTimeout(()=>{
        console.log("The recipie is almost ready"); 
    }, 2000); 
    setTimeout(()=>{
        console.log("The recipie is sending to the user"); 
    }, 3000); 
    setTimeout(()=>{
        console.log("The recippie is bla bla bla. The food name is ", foodName); 
        if(callback){
            callback(); 
        }
    }, 4000); 
}

getRecipie('fish curry', ()=>{
    getRecipie('sak sobji', ()=>{
    getRecipie('alo vaji', ()=>{
        getRecipie('gonda baji'); 
    });
    });
});




