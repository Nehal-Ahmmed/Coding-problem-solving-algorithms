#include<stdio.h>
int main(){
    //opening and reading an existing file
    FILE *f=fopen("nehal.txt","r");
    char str[100];
    while(fgets(str,100,f)!=NULL){
        printf("%s",str);
    }

    //creating a new file and writing 
    FILE *ptr=fopen("mehedi.txt","w");
    char str2[]="This is my prettiest sister's brohter as well as my moghavai";
    fputs(str2,ptr);
    fclose(ptr);


    FILE *even,*odd,*num;
    even=fopen("even.txt","w");
    odd=fopen("odd.txt","w");
    num=fopen("num.txt","r");

    int n;
    while(1){
        int ok=fscanf(num,"%d",&n);
        if(ok==EOF) break;
        if(n%2==0) fprintf(even,"%d\n",n);
        else fprintf(odd,"%d\n",n);
    }

    fclose(num);
    fclose(even);
    fclose(odd);



}