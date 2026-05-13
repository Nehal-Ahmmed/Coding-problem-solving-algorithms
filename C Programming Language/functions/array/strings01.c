 #include<stdio.h>


// int main()
// {
//     char arr[]={'h','e','l','l','o'};
//     int i=0;
//     while(i<5){
//         printf("%c",arr[i]);
//         i++;
//     }
//     return 0;
// }
int main(){
    char arr[]="Hello. College wallah is the best channel for coders.";
    int i=0;
    while(arr[i]!='\0'){
        printf("%c",arr[i]);
        i++;
    }
    return 0;
}