#include<stdio.h>
#include<string.h>

int main(){
    int count=0;
    FILE *str;
    char filename[100]="occurance.txt",word[100],temp[50];

     // Input file name and word to search
     
     printf("Enter the word to search: ");
     scanf("%s", word);

    str=fopen(filename,"r");

    while(1){
        int ok=fscanf(str,"%s",temp);
        if(ok==EOF) break;


        if(strcmp(temp,word)==0){
            count++;
        }
    }
  
    fclose(str);
    printf("%d",count);


}